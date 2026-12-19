using Conagua.Database;
using MySqlConnector;
using Xunit;

namespace Conagua.Tests;

public class DatabaseConfigTests : IDisposable
{
    private static readonly string[] Variables =
    {
        "CONAGUA_DB_HOST", "CONAGUA_DB_PORT", "CONAGUA_DB_USER",
        "CONAGUA_DB_PASSWORD", "CONAGUA_DB_NAME"
    };

    private readonly Dictionary<string, string?> _original = new();

    public DatabaseConfigTests()
    {
        foreach (string name in Variables)
        {
            _original[name] = Environment.GetEnvironmentVariable(name);
            Environment.SetEnvironmentVariable(name, null);
        }
    }

    public void Dispose()
    {
        foreach (string name in Variables)
        {
            Environment.SetEnvironmentVariable(name, _original[name]);
        }
    }

    [Fact]
    public void Defaults_AreSafeLocalValues()
    {
        Assert.Equal("127.0.0.1", DatabaseConfig.Host);
        Assert.Equal(3306u, DatabaseConfig.Port);
        Assert.Equal("conagua_user", DatabaseConfig.User);
        Assert.Equal(string.Empty, DatabaseConfig.Password);
        Assert.Equal("conaguadb", DatabaseConfig.Database);
    }

    [Fact]
    public void EnvironmentVariables_OverrideConfiguration()
    {
        Environment.SetEnvironmentVariable("CONAGUA_DB_HOST", "db.interno");
        Environment.SetEnvironmentVariable("CONAGUA_DB_PORT", "3307");
        Environment.SetEnvironmentVariable("CONAGUA_DB_USER", "gestion");
        Environment.SetEnvironmentVariable("CONAGUA_DB_PASSWORD", "secreto");
        Environment.SetEnvironmentVariable("CONAGUA_DB_NAME", "agua");

        var builder = new MySqlConnectionStringBuilder(DatabaseConfig.ConnectionString);

        Assert.Equal("db.interno", builder.Server);
        Assert.Equal(3307u, builder.Port);
        Assert.Equal("gestion", builder.UserID);
        Assert.Equal("secreto", builder.Password);
        Assert.Equal("agua", builder.Database);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("-1")]
    public void InvalidPort_FallsBackToDefault(string value)
    {
        Environment.SetEnvironmentVariable("CONAGUA_DB_PORT", value);

        Assert.Equal(3306u, DatabaseConfig.Port);
    }
}
