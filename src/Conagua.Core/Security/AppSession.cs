using System;

namespace Conagua.Security
{
    public static class AppSession
    {
        public static int UsuarioId { get; private set; }
        public static string UsuarioActual { get; private set; } = string.Empty;
        public static string RolActual { get; private set; } = string.Empty;

        public static bool EsAdministrador =>
            string.Equals(RolActual, Roles.Administrador, StringComparison.OrdinalIgnoreCase);

        public static void Iniciar(int usuarioId, string usuario, string rol)
        {
            UsuarioId = usuarioId;
            UsuarioActual = usuario ?? string.Empty;
            RolActual = rol ?? string.Empty;
        }

        public static void Cerrar()
        {
            UsuarioId = 0;
            UsuarioActual = string.Empty;
            RolActual = string.Empty;
        }
    }
}
