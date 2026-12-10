using Plugin.LocalNotification;
using Progreso.Core.Data;
using Progreso.Mobile.Pages;
using Progreso.Mobile.Services;

namespace Progreso.Mobile;

public static class MauiProgram
{
    private const string ApiBaseUrl = "https://progreso-api.onrender.com";

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        string rutaDb = RutaBaseDatos.ObtenerRuta();
        builder.Services.AddSingleton(new LocalDatabaseService(rutaDb));
        builder.Services.AddSingleton<MobileSessionService>();
        builder.Services.AddSingleton(new MobileApiClientService(ApiBaseUrl));
        builder.Services.AddSingleton<NotificacionMetaService>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<ConfiguracionPage>();
        builder.Services.AddTransient<FinanzasPage>();
        builder.Services.AddTransient<ProductividadPage>();
        builder.Services.AddTransient<SaludPage>();

        return builder.Build();
    }
}