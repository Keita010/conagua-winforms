using System;
using System.Drawing;
using System.IO;
using System.Reflection;

namespace Conagua
{
    internal static class AppImages
    {
        private static Image _login;
        private static Image _portada;

        public static Image Login => _login ??= Load("Conagua.Resources.login.png");

        public static Image Portada => _portada ??= Load("Conagua.Resources.portada.png");

        private static Image Load(string resourceName)
        {
            using Stream stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException(
                    "No se encontró el recurso " + resourceName + ".");
            using var image = Image.FromStream(stream);
            return new Bitmap(image);
        }
    }
}
