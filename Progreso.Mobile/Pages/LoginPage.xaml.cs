using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly MobileSessionService _session;
    private readonly MobileApiClientService _api;
    private readonly IServiceProvider _services;

    public LoginPage(MobileSessionService session, MobileApiClientService api, IServiceProvider services)
    {
        InitializeComponent();
        _session = session;
        _api = api;
        _services = services;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_session.UsuarioId.HasValue)
        {
            PanelLogin.IsVisible = false;
            PanelDesbloqueo.IsVisible = true;
            LblBienvenida.Text = $"Hola, {_session.Email}";

            // Intentar huella automáticamente si ya tiene sesión
            if (await _session.AutenticarConHuellaAsync())
                EntrarAlAppShell();
        }
        else
        {
            PanelLogin.IsVisible = true;
            PanelDesbloqueo.IsVisible = false;
        }
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        string email = EntryEmail.Text?.Trim() ?? string.Empty;
        string pass = EntryPassword.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
        {
            await DisplayAlertAsync("Campos requeridos", "Ingresá email y contraseña.", "OK");
            return;
        }

        var (ok, auth, error) = await _api.LoginAsync(email, pass);
        if (!ok || auth is null)
        {
            await DisplayAlertAsync("Error", error, "OK");
            return;
        }

        _session.GuardarSesion(auth.UsuarioId, auth.Email, auth.TokenJwt);

        if (!_session.TienePinConfigurado)
        {
            string? nuevoPin = await DisplayPromptAsync(
                "Configurar PIN",
                "Elegí un PIN numérico de 4 dígitos para acceso offline:",
                maxLength: 4,
                keyboard: Keyboard.Numeric);

            if (!string.IsNullOrWhiteSpace(nuevoPin) && nuevoPin.Length == 4 && nuevoPin.All(char.IsDigit))
                _session.GuardarPin(nuevoPin);
        }

        EntrarAlAppShell();
    }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        string email = EntryEmail.Text?.Trim() ?? string.Empty;
        string pass = EntryPassword.Text ?? string.Empty;

        var (ok, msg) = await _api.RegistrarAsync(email, pass);
        await DisplayAlertAsync(ok ? "Registro iniciado" : "Error", msg, "OK");
    }

    private async void OnVerificarClicked(object? sender, EventArgs e)
    {
        string email = EntryEmail.Text?.Trim() ?? string.Empty;
        string codigo = EntryCodigo.Text?.Trim() ?? string.Empty;

        var (ok, msg) = await _api.VerificarEmailAsync(email, codigo);
        await DisplayAlertAsync(ok ? "Email verificado" : "Error", msg, "OK");
    }

    private async void OnValidarPinClicked(object? sender, EventArgs e)
    {
        string pin = EntryPin.Text?.Trim() ?? string.Empty;
        if (_session.ValidarPin(pin))
        {
            EntrarAlAppShell();
        }
        else
        {
            await DisplayAlertAsync("Acceso denegado", "PIN incorrecto.", "OK");
            EntryPin.Text = string.Empty;
        }
    }

    private async void OnHuellaClicked(object? sender, EventArgs e)
    {
        if (await _session.AutenticarConHuellaAsync())
            EntrarAlAppShell();
        else
            await DisplayAlertAsync("Biometría", "No se pudo validar la huella.", "OK");
    }

    private void EntrarAlAppShell()
    {
        Application.Current!.Windows[0].Page = _services.GetRequiredService<AppShell>();
    }
}