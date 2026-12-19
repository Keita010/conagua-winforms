using System;
using System.Data;
using Conagua.Database;

namespace Conagua.Data
{
    public sealed class ConsumoMensual
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public int TarifaId { get; set; }
        public int ConsumoM3 { get; set; }
        public DateTime FechaConsumo { get; set; } = DateTime.Now;
        public decimal Cuota { get; set; }

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO consumos_mensuales
                    (usuario_id, tarifa_id, consumo_m3, fecha_consumo, cuota)
                VALUES
                    (@usuarioId, @tarifaId, @consumoM3, @fechaConsumo, @cuota)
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
                UPDATE consumos_mensuales
                SET usuario_id = @usuarioId, tarifa_id = @tarifaId,
                    consumo_m3 = @consumoM3, fecha_consumo = @fechaConsumo, cuota = @cuota
                WHERE id = @id
                """;
            AddParameters(command);
            command.Parameters.AddWithValue("@id", Id);
            return command.ExecuteNonQuery() > 0;
        }

        public static bool Eliminar(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM consumos_mensuales WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static DataTable Consulta(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, usuario_id, tarifa_id, consumo_m3, fecha_consumo, cuota
                FROM consumos_mensuales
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
                SELECT id, usuario, servicio, consumo_m3, cuota, fecha_consumo, calle
                FROM vista_consumos
                ORDER BY fecha_consumo DESC, id DESC
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private void AddParameters(MySqlConnector.MySqlCommand command)
        {
            command.Parameters.AddWithValue("@usuarioId", UsuarioId);
            command.Parameters.AddWithValue("@tarifaId", TarifaId);
            command.Parameters.AddWithValue("@consumoM3", ConsumoM3);
            command.Parameters.AddWithValue("@fechaConsumo", FechaConsumo);
            command.Parameters.AddWithValue("@cuota", Cuota);
        }
    }
}
