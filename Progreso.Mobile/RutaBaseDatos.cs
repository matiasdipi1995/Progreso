using System.IO;
using Microsoft.Maui.Storage;

namespace Progreso.Mobile
{
    public static class RutaBaseDatos
    {
        public static string ObtenerRuta()
        {
            return Path.Combine(FileSystem.AppDataDirectory, "progreso_local.db3");
        }
    }
}
