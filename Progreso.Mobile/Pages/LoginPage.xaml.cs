using Progreso.Core.Models;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly MobileSessionService _session;
    private readonly MobileApiClientService _api;
    private readonly IServiceProvider _services;

    private string _pinIngresado = string.Empty;

    public LoginPage(MobileSessionService session, MobileApiClientService api, IServiceProvider services)
    {
        InitializeComponent();
        _session = session;
        _api = api;
        _services = services;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_session.UsuarioId.HasValue)
        {
            PanelLogin.IsVisible = false;
            PanelDesbloqueo.IsVisible = true;
            LblBienvenida.Text = $"Hola, {_session.Email}";
            _pinIngresado = string.Empty;
            LblErrorPin.IsVisible = false;
            ActualizarIndicadoresPin();
        }
        else
        {
            PanelLogin.IsVisible = true;
            PanelDesbloqueo.IsVisible = false;
        }
    }

    private void MostrarCarga(bool cargando, string mensaje = "Verificando identidad...")
    {
        LblEstadoCarga.Text = mensaje;
        IndicadorCarga.IsRunning = cargando;
        PanelCargando.IsVisible = cargando;
        PanelLogin.IsEnabled = !cargando;
        PanelDesbloqueo.IsEnabled = !cargando;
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

        bool ok;
        AuthResponse? auth;
        string error;

        try
        {
            MostrarCarga(true, "Verificando identidad...");
            (ok, auth, error) = await _api.LoginAsync(email, pass);
        }
        finally
        {
            MostrarCarga(false);
        }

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

        bool ok;
        string msg;

        try
        {
            MostrarCarga(true, "Creando cuenta...");
            (ok, msg) = await _api.RegistrarAsync(email, pass);
        }
        finally
        {
            MostrarCarga(false);
        }

        await DisplayAlertAsync(ok ? "Registro iniciado" : "Error", msg, "OK");
    }

    private async void OnVerificarClicked(object? sender, EventArgs e)
    {
        string email = EntryEmail.Text?.Trim() ?? string.Empty;
        string codigo = EntryCodigo.Text?.Trim() ?? string.Empty;

        bool ok;
        string msg;

        try
        {
            MostrarCarga(true, "Verificando código...");
            (ok, msg) = await _api.VerificarEmailAsync(email, codigo);
        }
        finally
        {
            MostrarCarga(false);
        }

        await DisplayAlertAsync(ok ? "Email verificado" : "Error", msg, "OK");
    }

    // ==================== TABLERO PIN Y HUELLA ====================

    private async void OnNumeroPinClicked(object? sender, EventArgs e)
    {
        if (_pinIngresado.Length >= 4) return;
        if (sender is not Button btn) return;

        string digito = btn.CommandParameter?.ToString() ?? btn.Text ?? string.Empty;
        if (digito.Length != 1 || !char.IsDigit(digito[0])) return;

        LblErrorPin.IsVisible = false;
        _pinIngresado += digito;
        ActualizarIndicadoresPin();

        if (_pinIngresado.Length == 4)
        {
            if (_session.ValidarPin(_pinIngresado))
            {
                EntrarAlAppShell();
            }
            else
            {
                LblErrorPin.Text = "PIN incorrecto. Intentá de nuevo.";
                LblErrorPin.IsVisible = true;
                await Task.Delay(250);
                _pinIngresado = string.Empty;
                ActualizarIndicadoresPin();
            }
        }
    }

    private void OnBorrarPinClicked(object? sender, EventArgs e)
    {
        if (_pinIngresado.Length == 0) return;

        _pinIngresado = _pinIngresado[..^1];
        LblErrorPin.IsVisible = false;
        ActualizarIndicadoresPin();
    }

    private void ActualizarIndicadoresPin()
    {
        Border[] puntos = { PinDot1, PinDot2, PinDot3, PinDot4 };
        Color relleno = Color.FromArgb("#512BD4");

        for (int i = 0; i < puntos.Length; i++)
        {
            puntos[i].BackgroundColor = i < _pinIngresado.Length ? relleno : Colors.Transparent;
        }
    }

    private async void OnHuellaClicked(object? sender, EventArgs e)
    {
        try
        {
            if (await _session.AutenticarConHuellaAsync())
                EntrarAlAppShell();
            else
                await DisplayAlertAsync("Biometría", "No se pudo validar la huella.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Biometría no disponible", $"Usá tu PIN para ingresar. ({ex.Message})", "OK");
        }
    }

    private void EntrarAlAppShell()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Application.Current!.Windows[0].Page = _services.GetRequiredService<AppShell>();
        });
    }
}