using System;

namespace Conagua.Security
{
    public static class Roles
    {
        public const string Administrador = "ADMINISTRADOR";
        public const string Operador = "OPERADOR";

        public static readonly string[] Todos = { Administrador, Operador };

        public static bool EsValido(string rol)
        {
            return string.Equals(rol, Administrador, StringComparison.OrdinalIgnoreCase)
                || string.Equals(rol, Operador, StringComparison.OrdinalIgnoreCase);
        }

        public static string Normalizar(string rol)
        {
            if (!EsValido(rol))
            {
                throw new ArgumentException("El rol indicado no es válido.", nameof(rol));
            }
            return string.Equals(rol, Administrador, StringComparison.OrdinalIgnoreCase)
                ? Administrador
                : Operador;
        }
    }
}
