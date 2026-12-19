using System;
using System.Data;
using System.Globalization;
using Conagua.Database;
using Conagua.Security;

namespace Conagua.Data
{
    public sealed class UsuarioSistema
    {
        private const int MinPasswordLength = 8;

        public int Id { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public string Rol { get; set; } = Roles.Operador;

        public bool Guardar()
        {
            if (string.IsNullOrWhiteSpace(Usuario))
            {
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            }
            ValidatePassword(Clave);
            string rol = Roles.Normalizar(Rol);

            using var connection = DatabaseConnection.Open();
            using var duplicate = connection.CreateCommand();
            duplicate.CommandText =
                "SELECT COUNT(*) FROM usuarios_sistema WHERE usuario = @usuario";
            duplicate.Parameters.AddWithValue("@usuario", Usuario.Trim());
            if (Convert.ToInt32(duplicate.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException("Ya existe un usuario con ese nombre.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO usuarios_sistema (usuario, clave_hash, rol)
                VALUES (@usuario, @claveHash, @rol)
                """;
            command.Parameters.AddWithValue("@usuario", Usuario.Trim());
            command.Parameters.AddWithValue("@claveHash", PasswordHasher.Hash(Clave));
            command.Parameters.AddWithValue("@rol", rol);
            bool saved = command.ExecuteNonQuery() > 0;
            if (saved)
            {
                Id = (int)command.LastInsertedId;
            }
            return saved;
        }

        public bool Actualizar(string nuevaClave)
        {
            if (Id <= 0)
            {
                throw new InvalidOperationException("El usuario no tiene un identificador válido.");
            }
            string rol = Roles.Normalizar(Rol);
            bool changePassword = !string.IsNullOrEmpty(nuevaClave);
            if (changePassword)
            {
                ValidatePassword(nuevaClave);
            }

            using var connection = DatabaseConnection.Open();
            using var current = connection.CreateCommand();
            current.CommandText = "SELECT rol FROM usuarios_sistema WHERE id = @id";
            current.Parameters.AddWithValue("@id", Id);
            object currentRole = current.ExecuteScalar();
            if (currentRole == null)
            {
                return false;
            }
            if (string.Equals(
                    currentRole.ToString(),
                    Roles.Administrador,
                    StringComparison.OrdinalIgnoreCase)
                && rol != Roles.Administrador
                && ContarAdministradores() <= 1)
            {
                throw new InvalidOperationException("Debe quedar al menos un administrador.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = changePassword
                ? """
                  UPDATE usuarios_sistema
                  SET rol = @rol, clave_hash = @claveHash
                  WHERE id = @id
                  """
                : "UPDATE usuarios_sistema SET rol = @rol WHERE id = @id";
            command.Parameters.AddWithValue("@rol", rol);
            if (changePassword)
            {
                command.Parameters.AddWithValue("@claveHash", PasswordHasher.Hash(nuevaClave));
            }
            command.Parameters.AddWithValue("@id", Id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool Eliminar(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var target = connection.CreateCommand();
            target.CommandText = "SELECT rol FROM usuarios_sistema WHERE id = @id";
            target.Parameters.AddWithValue("@id", id);
            object role = target.ExecuteScalar();
            if (role == null)
            {
                return false;
            }
            if (string.Equals(
                    role.ToString(),
                    Roles.Administrador,
                    StringComparison.OrdinalIgnoreCase)
                && ContarAdministradores() <= 1)
            {
                throw new InvalidOperationException("Debe quedar al menos un administrador.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios_sistema WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static DataTable Consulta(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, usuario, rol
                FROM usuarios_sistema
                WHERE id = @id
                """;
            command.Parameters.AddWithValue("@id", id);
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static DataTable Reporte()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, usuario, rol
                FROM usuarios_sistema
                ORDER BY usuario
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static bool ExisteUsuario(string usuario, int? excluirId = null)
        {
            if (string.IsNullOrWhiteSpace(usuario))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT COUNT(*)
                FROM usuarios_sistema
                WHERE usuario = @usuario AND id <> @excluirId
                """;
            command.Parameters.AddWithValue("@usuario", usuario.Trim());
            command.Parameters.AddWithValue("@excluirId", excluirId ?? 0);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
        }

        public static int ContarAdministradores()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usuarios_sistema WHERE rol = @rol";
            command.Parameters.AddWithValue("@rol", Roles.Administrador);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }

        public static bool Autenticar(
            string usuario,
            string clave,
            out int id,
            out string rol)
        {
            id = 0;
            rol = string.Empty;
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(clave))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, clave_hash, rol
                FROM usuarios_sistema
                WHERE usuario = @usuario
                """;
            command.Parameters.AddWithValue("@usuario", usuario.Trim());
            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                return false;
            }

            string hash = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
            string storedRole = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
            if (!PasswordHasher.Verify(clave, hash) || !Roles.EsValido(storedRole))
            {
                return false;
            }
            id = reader.GetInt32(0);
            rol = Roles.Normalizar(storedRole);
            return true;
        }

        private static void ValidatePassword(string password)
        {
            if (password == null || password.Length < MinPasswordLength)
            {
                throw new ArgumentException(
                    "La contraseña debe tener al menos " + MinPasswordLength + " caracteres.");
            }
        }
    }
}
