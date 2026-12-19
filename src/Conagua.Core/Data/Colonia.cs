using System;
using System.Data;
using System.Globalization;
using Conagua.Database;

namespace Conagua.Data
{
    public sealed class Colonia
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string CodigoPostal { get; set; } = string.Empty;
        public int CiudadId { get; set; }

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO colonias (nombre, codigo_postal, ciudad_id)
                VALUES (@nombre, @codigoPostal, @ciudadId)
                """;
            AddParameters(command);
            bool saved = command.ExecuteNonQuery() > 0;
            if (saved)
            {
                Id = (int)command.LastInsertedId;
            }
            return saved;
        }

        public bool Actualizar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                UPDATE colonias
                SET nombre = @nombre, codigo_postal = @codigoPostal, ciudad_id = @ciudadId
                WHERE id = @id
                """;
            AddParameters(command);
            command.Parameters.AddWithValue("@id", Id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool Eliminar(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var related = connection.CreateCommand();
            related.CommandText = "SELECT COUNT(*) FROM usuarios WHERE colonia_id = @id";
            related.Parameters.AddWithValue("@id", id);
            if (Convert.ToInt32(related.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la colonia porque tiene usuarios registrados.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM colonias WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool ExisteNombre(string nombre, int ciudadId, int? excluirId = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT COUNT(*)
                FROM colonias
                WHERE ciudad_id = @ciudadId AND nombre = @nombre AND id <> @excluirId
                """;
            command.Parameters.AddWithValue("@ciudadId", ciudadId);
            command.Parameters.AddWithValue("@nombre", nombre.Trim());
            command.Parameters.AddWithValue("@excluirId", excluirId ?? 0);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
        }

        public static DataTable Consulta(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, nombre, codigo_postal, ciudad_id
                FROM colonias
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
                SELECT c.id, c.nombre, c.codigo_postal, ci.nombre AS ciudad
                FROM colonias c
                JOIN ciudades ci ON ci.id = c.ciudad_id
                ORDER BY ci.nombre, c.nombre
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static DataTable ListarParaSeleccion()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT c.id, CONCAT(c.nombre, ' (', ci.nombre, ')') AS nombre
                FROM colonias c
                JOIN ciudades ci ON ci.id = c.ciudad_id
                ORDER BY ci.nombre, c.nombre
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private void AddParameters(MySqlConnector.MySqlCommand command)
        {
            command.Parameters.AddWithValue("@nombre", Nombre.Trim());
            command.Parameters.AddWithValue(
                "@codigoPostal",
                string.IsNullOrWhiteSpace(CodigoPostal) ? DBNull.Value : CodigoPostal.Trim());
            command.Parameters.AddWithValue("@ciudadId", CiudadId);
        }
    }
}
