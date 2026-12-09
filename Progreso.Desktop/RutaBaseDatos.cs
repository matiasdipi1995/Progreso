using System;
using System.IO;

namespace Progreso.Desktop
{
    public static class RutaBaseDatos
    {
        public static string ObtenerRuta()
        {
            string carpetaApp = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Progreso");
            Directory.CreateDirectory(carpetaApp);
            return Path.Combine(carpetaApp, "progreso_local.db3");
        }
    }
}