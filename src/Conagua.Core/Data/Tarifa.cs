using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Conagua.Database;

namespace Conagua.Data
{
    public sealed class Tarifa
    {
        public int Id { get; set; }
        public int ServicioId { get; set; }
        public int ConsumoMin { get; set; }
        public int ConsumoMax { get; set; }
        public decimal Cuota { get; set; }

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO tarifas (servicio_id, consumo_min, consumo_max, cuota)
                VALUES (@servicioId, @consumoMin, @consumoMax, @cuota)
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
                UPDATE tarifas
                SET servicio_id = @servicioId, consumo_min = @consumoMin,
                    consumo_max = @consumoMax, cuota = @cuota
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
            related.CommandText =
                "SELECT COUNT(*) FROM consumos_mensuales WHERE tarifa_id = @id";
            related.Parameters.AddWithValue("@id", id);
            if (Convert.ToInt32(related.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar la tarifa porque está asociada a consumos registrados.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM tarifas WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static DataTable Consulta(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, servicio_id, consumo_min, consumo_max, cuota
                FROM tarifas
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
                SELECT id, servicio, consumo_min, consumo_max, cuota
                FROM vista_tarifas
                ORDER BY servicio, consumo_min
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        public static List<Tarifa> ListarPorServicio(int servicioId)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, servicio_id, consumo_min, consumo_max, cuota
                FROM tarifas
                WHERE servicio_id = @servicioId
                ORDER BY consumo_min, consumo_max, id
                """;
            command.Parameters.AddWithValue("@servicioId", servicioId);
            var tarifas = new List<Tarifa>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                tarifas.Add(new Tarifa
                {
                    Id = reader.GetInt32(0),
                    ServicioId = reader.GetInt32(1),
                    ConsumoMin = reader.GetInt32(2),
                    ConsumoMax = reader.GetInt32(3),
                    Cuota = reader.GetDecimal(4)
                });
            }
            return tarifas;
        }

        public static Tarifa Seleccionar(IReadOnlyList<Tarifa> tarifas, int consumoM3)
        {
            ArgumentNullException.ThrowIfNull(tarifas);
            if (consumoM3 < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(consumoM3),
                    "El consumo no puede ser negativo.");
            }

            foreach (Tarifa tarifa in tarifas)
            {
                if (consumoM3 >= tarifa.ConsumoMin && consumoM3 <= tarifa.ConsumoMax)
                {
                    return tarifa;
                }
            }
            throw new InvalidOperationException(
                "No existe una tarifa configurada para un consumo de " +
                consumoM3.ToString(CultureInfo.InvariantCulture) + " m³.");
        }

        public static Tarifa ObtenerAplicable(int servicioId, int consumoM3)
        {
            return Seleccionar(ListarPorServicio(servicioId), consumoM3);
        }

        public static bool RangoValido(int consumoMin, int consumoMax, decimal cuota)
        {
            return consumoMin >= 0 && consumoMax >= consumoMin && cuota >= 0m;
        }

        public static bool SeSolapa(int minA, int maxA, int minB, int maxB)
        {
            return minA <= maxB && minB <= maxA;
        }

        public static bool SeSolapaConAlguna(
            IReadOnlyList<Tarifa> tarifas,
            int consumoMin,
            int consumoMax,
            int? excluirId = null)
        {
            ArgumentNullException.ThrowIfNull(tarifas);
            foreach (Tarifa tarifa in tarifas)
            {
                if (excluirId.HasValue && tarifa.Id == excluirId.Value)
                {
                    continue;
                }
                if (SeSolapa(consumoMin, consumoMax, tarifa.ConsumoMin, tarifa.ConsumoMax))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool ExisteSolapamiento(
            int servicioId,
            int consumoMin,
            int consumoMax,
            int? excluirId = null)
        {
            return SeSolapaConAlguna(
                ListarPorServicio(servicioId), consumoMin, consumoMax, excluirId);
        }

        private void AddParameters(MySqlConnector.MySqlCommand command)
        {
            command.Parameters.AddWithValue("@servicioId", ServicioId);
            command.Parameters.AddWithValue("@consumoMin", ConsumoMin);
            command.Parameters.AddWithValue("@consumoMax", ConsumoMax);
            command.Parameters.AddWithValue("@cuota", Cuota);
        }
    }
}
