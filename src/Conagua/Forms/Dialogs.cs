using System;
using System.Windows.Forms;
using MySqlConnector;

namespace Conagua.Forms
{
    internal static class Dialogs
    {
        private const string Caption = "Sistema de Gestión CONAGUA";

        public static void Info(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warn(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(IWin32Window owner, string message)
        {
            MessageBox.Show(
                owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Error(IWin32Window owner, string context, Exception ex)
        {
            string message;
            if (ex is InvalidOperationException or ArgumentException)
            {
                message = ex.Message;
            }
            else if (ex is MySqlException
                && ex.Message.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
            {
                message = "Ya existe un registro con ese valor.";
            }
            else if (ex is MySqlException mysql)
            {
                message = "No se pudo completar la operación con la base de datos.\n\n" +
                    mysql.Message;
            }
            else
            {
                message = context + "\n\n" + ex.Message;
            }
            Error(owner, message);
        }
    }
}
