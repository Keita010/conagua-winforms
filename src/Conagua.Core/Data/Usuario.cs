using System;
using System.Data;
using System.Globalization;
using Conagua.Database;

namespace Conagua.Data
{
    public sealed class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string Calle { get; set; } = string.Empty;
        public string NumCasa { get; set; } = string.Empty;
        public int ColoniaId { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public int ServicioId { get; set; }

        public bool Guardar()
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                INSERT INTO usuarios
                    (nombre, fecha_registro, calle, num_casa,
                     colonia_id, telefono, servicio_id)
                VALUES
                    (@nombre, @fechaRegistro, @calle, @numCasa,
                     @coloniaId, @telefono, @servicioId)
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
                UPDATE usuarios
                SET nombre = @nombre, fecha_registro = @fechaRegistro, calle = @calle,
                    num_casa = @numCasa, colonia_id = @coloniaId,
                    telefono = @telefono, servicio_id = @servicioId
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
                "SELECT COUNT(*) FROM consumos_mensuales WHERE usuario_id = @id";
            related.Parameters.AddWithValue("@id", id);
            if (Convert.ToInt32(related.ExecuteScalar(), CultureInfo.InvariantCulture) > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar el usuario porque tiene consumos registrados.");
            }

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM usuarios WHERE id = @id";
            command.Parameters.AddWithValue("@id", id);
            return command.ExecuteNonQuery() > 0;
        }

        public static DataTable Consulta(int id)
        {
            using var connection = DatabaseConnection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT id, nombre, fecha_registro, calle, num_casa,
                       colonia_id, telefono, servicio_id
                FROM usuarios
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
                SELECT id, nombre, fecha_registro, calle, num_casa,
                       colonia, telefono, servicio
                FROM vista_usuarios
                ORDER BY id
                """;
            var table = new DataTable();
            using var reader = command.ExecuteReader();
            table.Load(reader);
            return table;
        }

        private void AddParameters(MySqlConnector.MySqlCommand command)
        {
            command.Parameters.AddWithValue("@nombre", Nombre.Trim());
            command.Parameters.AddWithValue("@fechaRegistro", FechaRegistro);
            command.Parameters.AddWithValue("@calle", Calle.Trim());
            command.Parameters.AddWithValue("@numCasa", NumCasa.Trim());
            command.Parameters.AddWithValue("@coloniaId", ColoniaId);
            command.Parameters.AddWithValue(
                "@telefono",
                string.IsNullOrWhiteSpace(Telefono) ? DBNull.Value : Telefono.Trim());
            command.Parameters.AddWithValue("@servicioId", ServicioId);
        }
    }
}
