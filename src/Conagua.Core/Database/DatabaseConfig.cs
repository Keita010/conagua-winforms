using System;
using System.Globalization;
using MySqlConnector;

namespace Conagua.Database
{
    public static class DatabaseConfig
    {
        public static string Host =>
            Environment.GetEnvironmentVariable("CONAGUA_DB_HOST") ?? "127.0.0.1";

        public static uint Port
        {
            get
            {
                string value = Environment.GetEnvironmentVariable("CONAGUA_DB_PORT");
                if (uint.TryParse(
                        value,
                        NumberStyles.None,
                        CultureInfo.InvariantCulture,
                        out uint port)
                    && port > 0 && port <= 65535)
                {
                    return port;
                }
                return 3306;
            }
        }

        public static string User =>
            Environment.GetEnvironmentVariable("CONAGUA_DB_USER") ?? "conagua_user";

        public static string Password =>
            Environment.GetEnvironmentVariable("CONAGUA_DB_PASSWORD") ?? string.Empty;

        public static string Database =>
            Environment.GetEnvironmentVariable("CONAGUA_DB_NAME") ?? "conaguadb";

        public static string ConnectionString
        {
            get
            {
                var builder = new MySqlConnectionStringBuilder
                {
                    Server = Host,
                    Port = Port,
                    UserID = User,
                    Password = Password,
                    Database = Database,
                    ConnectionTimeout = 10,
                    DefaultCommandTimeout = 30
                };
                return builder.ConnectionString;
            }
        }
    }
}
