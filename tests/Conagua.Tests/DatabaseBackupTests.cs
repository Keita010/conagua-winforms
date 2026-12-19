using System.Diagnostics;
using Conagua.Database;
using Xunit;

namespace Conagua.Tests;

public class DatabaseBackupTests : IDisposable
{
    private static readonly string[] Variables =
    {
        "CONAGUA_DB_HOST", "CONAGUA_DB_PORT", "CONAGUA_DB_USER",
        "CONAGUA_DB_PASSWORD", "CONAGUA_DB_NAME", "MYSQL_PWD"
    };

    private readonly Dictionary<string, string?> _original = new();

    public DatabaseBackupTests()
    {
        foreach (string name in Variables)
        {
            _original[name] = Environment.GetEnvironmentVariable(name);
            Environment.SetEnvironmentVariable(name, null);
        }
        Environment.SetEnvironmentVariable("CONAGUA_DB_HOST", "db.interno");
        Environment.SetEnvironmentVariable("CONAGUA_DB_PORT", "3307");
        Environment.SetEnvironmentVariable("CONAGUA_DB_USER", "gestion");
        Environment.SetEnvironmentVariable("CONAGUA_DB_PASSWORD", "secreto-super");
        Environment.SetEnvironmentVariable("CONAGUA_DB_NAME", "agua");
    }

    public void Dispose()
    {
        foreach (string name in Variables)
        {
            Environment.SetEnvironmentVariable(name, _original[name]);
        }
    }

    [Fact]
    public void BackupStartInfo_UsesArgumentListAndEnvironmentPassword()
    {
        const string path = @"C:\Respaldos\respaldo con espacios.sql";

        ProcessStartInfo info = DatabaseBackup.CreateBackupStartInfo(path);

        Assert.Equal("mysqldump", info.FileName);
        Assert.False(info.UseShellExecute);
        Assert.True(info.CreateNoWindow);
        Assert.True(info.RedirectStandardError);
        Assert.False(info.RedirectStandardOutput);
        Assert.False(info.RedirectStandardInput);
        Assert.NotEqual("cmd.exe", info.FileName, StringComparer.OrdinalIgnoreCase);
        Assert.Contains("--host=db.interno", info.ArgumentList);
        Assert.Contains("--port=3307", info.ArgumentList);
        Assert.Contains("--user=gestion", info.ArgumentList);
        Assert.Contains("--single-transaction", info.ArgumentList);
        Assert.Contains("--result-file=" + path, info.ArgumentList);
        Assert.Contains("agua", info.ArgumentList);
        Assert.Equal("secreto-super", info.Environment["MYSQL_PWD"]);
        Assert.DoesNotContain(
            info.ArgumentList, arg => arg.Contains("secreto-super", StringComparison.Ordinal));
        Assert.DoesNotContain(
            info.ArgumentList,
            arg => arg.StartsWith("--password", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void RestoreStartInfo_RedirectsInputAndKeepsPasswordOutOfArguments()
    {
        ProcessStartInfo info = DatabaseBackup.CreateRestoreStartInfo();

        Assert.Equal("mysql", info.FileName);
        Assert.False(info.UseShellExecute);
        Assert.True(info.RedirectStandardError);
        Assert.True(info.RedirectStandardInput);
        Assert.False(info.RedirectStandardOutput);
        Assert.Contains("--host=db.interno", info.ArgumentList);
        Assert.Contains("--port=3307", info.ArgumentList);
        Assert.Contains("--user=gestion", info.ArgumentList);
        Assert.Contains("agua", info.ArgumentList);
        Assert.Equal("secreto-super", info.Environment["MYSQL_PWD"]);
        Assert.DoesNotContain(
            info.ArgumentList, arg => arg.Contains("secreto-super", StringComparison.Ordinal));
    }

    [Fact]
    public void StartInfo_WithoutPassword_DoesNotExposeMysqlPwd()
    {
        Environment.SetEnvironmentVariable("CONAGUA_DB_PASSWORD", null);

        ProcessStartInfo backup = DatabaseBackup.CreateBackupStartInfo("respaldo.sql");
        ProcessStartInfo restore = DatabaseBackup.CreateRestoreStartInfo();

        Assert.False(backup.Environment.ContainsKey("MYSQL_PWD"));
        Assert.False(restore.Environment.ContainsKey("MYSQL_PWD"));
    }

    [Fact]
    public void Backup_InvalidPath_Throws()
    {
        Assert.Throws<ArgumentException>(() => DatabaseBackup.Backup(" "));
    }

    [Fact]
    public void Restore_MissingFile_Throws()
    {
        string missing = Path.Combine(
            Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".sql");

        Assert.Throws<FileNotFoundException>(() => DatabaseBackup.Restore(missing));
    }

    [Fact]
    public void StripDefiner_RemovesDefinerFromCreateStatementsOnly()
    {
        const string view = "CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` " +
            "SQL SECURITY DEFINER VIEW `vista` AS select 1";
        const string insert = "INSERT INTO textos VALUES ('DEFINER=`root`@`localhost`');";

        string cleanView = DatabaseBackup.StripDefiner(view);

        Assert.DoesNotContain("DEFINER=`root`", cleanView);
        Assert.Contains("SQL SECURITY DEFINER VIEW `vista`", cleanView);
        Assert.Equal(insert, DatabaseBackup.StripDefiner(insert));
        Assert.Equal("SELECT 1", DatabaseBackup.StripDefiner("SELECT 1"));
    }
}
