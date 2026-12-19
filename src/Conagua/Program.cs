using System;
using System.Threading;
using System.Windows.Forms;
using Conagua.Forms;
using MySqlConnector;

namespace Conagua
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            Application.Run(new LoginForm());
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            string message = e.Exception is MySqlException
                ? "No se pudo conectar con la base de datos. " +
                  "Revisa las variables CONAGUA_DB_* y que MySQL esté disponible."
                : "Ocurrió un error inesperado: " + e.Exception.Message;
            MessageBox.Show(
                message,
                "Sistema de Gestión CONAGUA",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
