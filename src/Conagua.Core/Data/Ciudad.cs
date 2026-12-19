using System;
using System.Data;
using System.Globalization;
using Conagua.Database;

namespace Conagua.Data
{
    public sealed class Ciudad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO ciudades (nombre) VALUES (@nombre)";
            command.Parameters.AddWithValue("@nombre", Nombre.Trim());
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
            command.CommandText = "UPDATE ciudades SET nombre = @nombre WHERE id = @id";
            command.Parameters.AddWithValue("@nombre", Nombre.Trim());
            command.Parameters.AddWithValue("@id", Id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool Eliminar(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var related = connection.CreateCommand();
            related.CommandText = "SELECT COUNT(*) FROM colonias WHERE ciudad_id = @id";
            related.Parameters.AddWithValue("@id", id);
            if (Convert.ToInt32(related.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la ciudad porque tiene colonias registradas.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM ciudades WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool ExisteNombre(string nombre, int? excluirId = null)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return false;
            }

            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT COUNT(*)
                FROM ciudades
                WHERE nombre = @nombre AND id <> @excluirId
                """;
            command.Parameters.AddWithValue("@nombre", nombre.Trim());
            command.Parameters.AddWithValue("@excluirId", excluirId ?? 0);
            return Convert.ToInt32(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
        }

        public static DataTable Reporte()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, nombre FROM ciudades ORDER BY nombre";
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }
    }
}
