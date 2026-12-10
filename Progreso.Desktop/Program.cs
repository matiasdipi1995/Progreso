using Progreso.Core.Data;
using Progreso.Desktop.Services;

namespace Progreso.Desktop;

internal static class Program
{
    private const string ApiBaseUrl = "https://progreso-api.onrender.com";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        string rutaDb = RutaBaseDatos.ObtenerRuta();
        var dbService = new LocalDatabaseService(rutaDb);
        dbService.InicializarAsync().GetAwaiter().GetResult();

        var sesionService = new SesionLocalService();
        using var apiClient = new ApiClientService(ApiBaseUrl);

        var sesion = sesionService.CargarSesion();

        if (sesion is null)
        {
            using var formLogin = new FormLogin(apiClient, sesionService);
            if (formLogin.ShowDialog() != DialogResult.OK || !formLogin.LoginExitoso)
                return;

            sesion = sesionService.CargarSesion();
            if (sesion is null) return;

            using var formCrearPin = new FormPin(sesionService, modoCrearPin: true);
            if (formCrearPin.ShowDialog() != DialogResult.OK || !formCrearPin.Autenticado)
                return;
        }
        else if (!string.IsNullOrWhiteSpace(sesion.PinHash))
        {
            using var formPin = new FormPin(sesionService, modoCrearPin: false);
            if (formPin.ShowDialog() != DialogResult.OK || !formPin.Autenticado)
                return;
        }

        Application.Run(new Form1(dbService, sesionService, apiClient));
    }
}