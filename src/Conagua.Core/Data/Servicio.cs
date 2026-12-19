using System.Data;
using Conagua.Database;

namespace Conagua.Data
{
    public static class Servicio
    {
        public static DataTable Reporte()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT id, tipo FROM servicios ORDER BY tipo";
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static string ObtenerTipo(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT tipo FROM servicios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            object result = command.ExecuteScalar();
            return result is string tipo ? tipo : string.Empty;
        }
    }
}
