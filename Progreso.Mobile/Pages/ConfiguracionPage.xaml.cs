using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class ConfiguracionPage : ContentPage
{
    private readonly LocalDatabaseService _db;
    private readonly MobileSessionService _session;
    private readonly MobileApiClientService _api;
    private readonly IServiceProvider _services;

    public ConfiguracionPage(
        LocalDatabaseService db,
        MobileSessionService session,
        MobileApiClientService api,
        IServiceProvider services)
    {
        InitializeComponent();
        _db = db;
        _session = session;
        _api = api;
        _services = services;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefrescarEstado();
    }

    private void RefrescarEstado()
    {
        string sync = _session.UltimaSincronizacionUtc.HasValue
            ? _session.UltimaSincronizacionUtc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            : "Nunca";

        LblEstado.Text = $"Usuario: {_session.Email}\nÚltima sincronización: {sync}";
    }

    private async void OnSincronizarClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || string.IsNullOrWhiteSpace(_session.TokenJwt))
        {
            await DisplayAlertAsync("Sesión requerida", "Iniciá sesión para sincronizar.", "OK");
            return;
        }

        BtnSincronizar.IsEnabled = false;
        LblEstado.Text = "Sincronizando con la nube...";

        try
        {
            var res = await _api.SincronizarAsync(_db, _session.UsuarioId.Value, _session.TokenJwt);
            if (res.Exito)
            {
                _session.UltimaSincronizacionUtc = res.FechaSyncUtc ?? DateTime.UtcNow;
                RefrescarEstado();
                await DisplayAlertAsync("Éxito", res.Mensaje, "OK");
            }
            else
            {
                RefrescarEstado();
                await DisplayAlertAsync("Aviso", res.Mensaje, "OK");
            }
        }
        finally
        {
            BtnSincronizar.IsEnabled = true;
        }
    }

    private async void OnCambiarPinClicked(object? sender, EventArgs e)
    {
        string? pin = await DisplayPromptAsync(
            "Nuevo PIN",
            "Ingresá 4 dígitos numéricos:",
            maxLength: 4,
            keyboard: Keyboard.Numeric);

        if (string.IsNullOrWhiteSpace(pin) || pin.Length != 4 || !pin.All(char.IsDigit))
        {
            await DisplayAlertAsync("PIN inválido", "Debe tener exactamente 4 dígitos.", "OK");
            return;
        }

        _session.GuardarPin(pin);
        await DisplayAlertAsync("Guardado", "PIN actualizado correctamente.", "OK");
    }

    private async void OnReiniciarAppClicked(object? sender, EventArgs e)
    {
        bool c1 = await DisplayAlertAsync("Confirmación 1 de 2",
            "¿Seguro que querés borrar todos los datos locales de tu cuenta?", "Sí, continuar", "Cancelar");
        if (!c1) return;

        bool c2 = await DisplayAlertAsync("Confirmación 2 de 2",
            "Se eliminarán billeteras, metas, tareas, rutinas y registros locales. ¿Confirmás?", "Borrar todo", "Cancelar");
        if (!c2) return;

        if (_session.UsuarioId.HasValue)
        {
            Guid uid = _session.UsuarioId.Value;
            await new RepositorioSincronizable<Billetera>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<MovimientoBilletera>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<MetaAhorro>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<TareaTemporal>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<PasoTarea>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<RutinaFija>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<RegistroRutinaDiaria>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<PerfilSalud>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<RegistroPeso>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<RegistroHabitoTiempo>(_db).BorrarTodoUsuarioAsync(uid);
            await new RepositorioSincronizable<LibroLectura>(_db).BorrarTodoUsuarioAsync(uid);
        }

        _session.LimpiarSesionLocal();
        Application.Current!.Windows[0].Page = _services.GetRequiredService<LoginPage>();
    }
}