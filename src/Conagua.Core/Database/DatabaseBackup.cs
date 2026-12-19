using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Conagua.Database
{
    public static class DatabaseBackup
    {
        private static readonly Regex DefinerPattern = new(
            @"DEFINER=`[^`]*`@`[^`]*`\s*",
            RegexOptions.Compiled);
        public static void Backup(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("La ruta del respaldo no es válida.", nameof(filePath));
            }

            ProcessStartInfo startInfo = CreateBackupStartInfo(filePath);
            using Process process = Process.Start(startInfo)
                ?? throw new InvalidOperationException("No se pudo iniciar mysqldump.");
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    "mysqldump terminó con código " + process.ExitCode + ". " + error.Trim());
            }
        }

        public static void Restore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new FileNotFoundException("No se encontró el archivo SQL.", filePath);
            }

            ProcessStartInfo startInfo = CreateRestoreStartInfo();
            using Process process = Process.Start(startInfo)
                ?? throw new InvalidOperationException("No se pudo iniciar mysql.");
            var errorTask = process.StandardError.ReadToEndAsync();
            using (var reader = new StreamReader(filePath, Encoding.UTF8, true))
            using (var writer = new StreamWriter(
                process.StandardInput.BaseStream,
                new UTF8Encoding(false),
                8192,
                leaveOpen: true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    writer.WriteLine(StripDefiner(line));
                }
                writer.Flush();
            }
            process.StandardInput.Close();
            process.WaitForExit();
            string error = errorTask.GetAwaiter().GetResult();
            if (process.ExitCode != 0)
            {
                throw new InvalidOperationException(
                    "mysql terminó con código " + process.ExitCode + ". " + error.Trim());
            }
        }

        internal static string StripDefiner(string line)
        {
            if (string.IsNullOrEmpty(line)
                || !line.StartsWith("CREATE ", StringComparison.OrdinalIgnoreCase)
                || !line.Contains("DEFINER=", StringComparison.Ordinal))
            {
                return line ?? string.Empty;
            }
            return DefinerPattern.Replace(line, string.Empty);
        }

        internal static ProcessStartInfo CreateBackupStartInfo(string filePath)
        {
            ProcessStartInfo startInfo = CreateStartInfo("mysqldump");
            startInfo.ArgumentList.Add("--host=" + DatabaseConfig.Host);
            startInfo.ArgumentList.Add(
                "--port=" + DatabaseConfig.Port.ToString(CultureInfo.InvariantCulture));
            startInfo.ArgumentList.Add("--user=" + DatabaseConfig.User);
            startInfo.ArgumentList.Add("--default-character-set=utf8mb4");
            startInfo.ArgumentList.Add("--single-transaction");
            startInfo.ArgumentList.Add("--no-tablespaces");
            startInfo.ArgumentList.Add("--result-file=" + filePath);
            startInfo.ArgumentList.Add(DatabaseConfig.Database);
            return startInfo;
        }

        internal static ProcessStartInfo CreateRestoreStartInfo()
        {
            ProcessStartInfo startInfo = CreateStartInfo("mysql");
            startInfo.RedirectStandardInput = true;
            startInfo.ArgumentList.Add("--host=" + DatabaseConfig.Host);
            startInfo.ArgumentList.Add(
                "--port=" + DatabaseConfig.Port.ToString(CultureInfo.InvariantCulture));
            startInfo.ArgumentList.Add("--user=" + DatabaseConfig.User);
            startInfo.ArgumentList.Add("--default-character-set=utf8mb4");
            startInfo.ArgumentList.Add(DatabaseConfig.Database);
            return startInfo;
        }

        private static ProcessStartInfo CreateStartInfo(string executable)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = executable,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };
            if (!string.IsNullOrEmpty(DatabaseConfig.Password))
            {
                startInfo.Environment["MYSQL_PWD"] = DatabaseConfig.Password;
            }
            return startInfo;
        }
    }
}
