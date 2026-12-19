using System;
using MySqlConnector;

namespace Conagua.Database
{
    public static class DatabaseConnection
    {
        public static MySqlConnection Open()
        {
            var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }
    }
}
