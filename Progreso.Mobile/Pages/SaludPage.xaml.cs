using System.Globalization;
using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Core.Services;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class SaludPage : ContentPage
{
    private readonly CalculadoraSaludService _calcSalud = new();
    private readonly LocalDatabaseService _db;
    private readonly MobileSessionService _session;

    private readonly RepositorioSincronizable<PerfilSalud> _repoPerfiles;
    private readonly RepositorioSincronizable<RegistroPeso> _repoPesos;
    private readonly RepositorioSincronizable<RegistroHabitoTiempo> _repoTiempo;
    private readonly RepositorioSincronizable<LibroLectura> _repoLibros;

    private PerfilSalud? _perfil;
    private List<RegistroPeso> _pesos = new();
    private List<RegistroHabitoTiempo> _tiempos = new();
    private List<string> _nombresHabitos = new();
    private List<LibroLectura> _libros = new();

    public SaludPage(LocalDatabaseService db, MobileSessionService session)
    {
        InitializeComponent();
        _db = db;
        _session = session;

        _repoPerfiles = new RepositorioSincronizable<PerfilSalud>(_db);
        _repoPesos = new RepositorioSincronizable<RegistroPeso>(_db);
        _repoTiempo = new RepositorioSincronizable<RegistroHabitoTiempo>(_db);
        _repoLibros = new RepositorioSincronizable<LibroLectura>(_db);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefrescarTodoAsync();
    }

    public async Task RefrescarTodoAsync(string? seleccionarHabito = null, Guid? seleccionarLibroId = null)
    {
        if (!_session.UsuarioId.HasValue) return;
        Guid uid = _session.UsuarioId.Value;

        string? habitoPrevio = seleccionarHabito ?? ObtenerHabitoSeleccionado();
        Guid? libroPrevioId = seleccionarLibroId ?? ObtenerLibroSeleccionado()?.Id;

        _perfil = (await _repoPerfiles.ObtenerActivosAsync(uid)).OrderByDescending(p => p.UltimaModificacionUtc).FirstOrDefault();
        _pesos = (await _repoPesos.ObtenerActivosAsync(uid)).OrderByDescending(p => p.FechaRegistroUtc).ToList();
        _tiempos = (await _repoTiempo.ObtenerActivosAsync(uid)).OrderByDescending(t => t.FechaRegistroUtc).ToList();
        _libros = (await _repoLibros.ObtenerActivosAsync(uid)).OrderBy(l => l.Titulo).ToList();

        ActualizarSalud();
        CargarPickerHabitos(habitoPrevio);
        CargarPickerLibros(libroPrevioId);
    }

    private static double ParseDouble(string? txt)
    {
        double.TryParse(txt?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double val);
        return val;
    }

    // ==================== PESO E IMC ====================

    private async void OnGuardarPerfilClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        double alt = ParseDouble(EntryAltura.Text);
        double ini = ParseDouble(EntryPesoInicial.Text);
        double obj = ParseDouble(EntryPesoObjetivo.Text);
        if (alt <= 0 || ini <= 0)
        {
            await DisplayAlertAsync("Datos requeridos", "Ingresá una altura y un peso inicial mayores a cero.", "OK");
            return;
        }

        _perfil ??= new PerfilSalud();
        _perfil.AlturaCm = alt;
        _perfil.PesoInicialKg = ini;
        _perfil.PesoObjetivoKg = obj;

        await _repoPerfiles.GuardarAsync(_perfil, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
        await DisplayAlertAsync("Perfil guardado", "Se actualizó tu perfil de salud.", "OK");
    }

    private async void OnRegistrarPesoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        double actual = ParseDouble(EntryPesoActual.Text);
        if (actual <= 0)
        {
            await DisplayAlertAsync("Dato inválido", "Ingresá un peso mayor a cero.", "OK");
            return;
        }

        await _repoPesos.GuardarAsync(new RegistroPeso { PesoKg = actual, FechaRegistroUtc = DateTime.UtcNow }, _session.UsuarioId.Value);
        EntryPesoActual.Text = string.Empty;
        await RefrescarTodoAsync();
        await DisplayAlertAsync("Peso registrado", $"Se registró {actual:N1} kg.", "OK");
    }

    private void ActualizarSalud()
    {
        if (_perfil is not null)
        {
            if (_perfil.AlturaCm > 0) EntryAltura.Text = _perfil.AlturaCm.ToString(CultureInfo.InvariantCulture);
            if (_perfil.PesoInicialKg > 0) EntryPesoInicial.Text = _perfil.PesoInicialKg.ToString(CultureInfo.InvariantCulture);
            if (_perfil.PesoObjetivoKg > 0) EntryPesoObjetivo.Text = _perfil.PesoObjetivoKg.ToString(CultureInfo.InvariantCulture);
        }

        double pesoActual = _pesos.FirstOrDefault()?.PesoKg ?? _perfil?.PesoInicialKg ?? 0;
        if (_perfil is not null && _perfil.AlturaCm > 0 && pesoActual > 0)
        {
            var res = _calcSalud.CalcularProgresoPeso(
                _perfil.AlturaCm,
                _perfil.PesoInicialKg > 0 ? _perfil.PesoInicialKg : pesoActual,
                pesoActual,
                _perfil.PesoObjetivoKg);

            ProgPesoInvertido.Progress = Math.Clamp(res.PorcentajeProgresoInvertido / 100.0, 0.0, 1.0);
            LblImc.Text = $"IMC: {res.Imc:N1} ({res.Semaforo}) | Faltan: {res.KilosHastaPesoIdeal:N1} kg | Avance: {res.PorcentajeProgresoInvertido:N1}%";
        }
        else
        {
            ProgPesoInvertido.Progress = 0;
            LblImc.Text = "Completá altura y peso para ver tu IMC.";
        }
    }

    // ==================== HÁBITOS DE TIEMPO ====================

    private string? ObtenerHabitoSeleccionado()
    {
        int idx = PickerHabitos.SelectedIndex;
        return (idx >= 0 && idx < _nombresHabitos.Count) ? _nombresHabitos[idx] : null;
    }

    private void CargarPickerHabitos(string? habitoPrevio)
    {
        _nombresHabitos = _tiempos
            .Select(t => t.NombreHabito.Trim())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n)
            .ToList();

        PickerHabitos.ItemsSource = _nombresHabitos;

        if (_nombresHabitos.Count > 0)
        {
            int idx = string.IsNullOrWhiteSpace(habitoPrevio)
                ? 0
                : _nombresHabitos.FindIndex(n => string.Equals(n, habitoPrevio, StringComparison.OrdinalIgnoreCase));
            PickerHabitos.SelectedIndex = idx >= 0 ? idx : 0;
        }
        else
        {
            PickerHabitos.SelectedIndex = -1;
        }

        ActualizarVistaHabitoSeleccionado();
    }

    private void OnHabitoChanged(object? sender, EventArgs e)
    {
        ActualizarVistaHabitoSeleccionado();
    }

    private void ActualizarVistaHabitoSeleccionado()
    {
        string? habito = ObtenerHabitoSeleccionado();
        if (string.IsNullOrWhiteSpace(habito))
        {
            LblResumenTiempo.Text = "Todavía no registraste hábitos de tiempo.";
            CvTiempos.ItemsSource = null;
            return;
        }

        var sesiones = _tiempos
            .Where(t => string.Equals(t.NombreHabito.Trim(), habito, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(t => t.FechaRegistroUtc)
            .ToList();

        int total = sesiones.Sum(t => t.Minutos);
        int record = sesiones.Count > 0 ? sesiones.Max(t => t.Minutos) : 0;
        LblResumenTiempo.Text = $"{habito}: {total} min acumulados | Récord: {record} min";

        CvTiempos.ItemsSource = sesiones.Select(s => new
        {
            Resumen = $"{s.FechaRegistroUtc.ToLocalTime():dd/MM} - {s.Minutos} min" +
                      (string.IsNullOrWhiteSpace(s.Notas) ? string.Empty : $" ({s.Notas})")
        }).ToList();
    }

    private async void OnRegistrarTiempoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        int.TryParse(EntryMinutos.Text, out int min);
        if (min <= 0)
        {
            await DisplayAlertAsync("Minutos inválidos", "Ingresá una cantidad de minutos mayor a cero.", "OK");
            return;
        }

        string nuevo = EntryNuevoHabito.Text?.Trim() ?? string.Empty;
        string nombreHabito = !string.IsNullOrWhiteSpace(nuevo)
            ? nuevo
            : ObtenerHabitoSeleccionado() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombreHabito))
        {
            await DisplayAlertAsync("Hábito requerido", "Seleccioná un hábito existente o escribí uno nuevo.", "OK");
            return;
        }

        await _repoTiempo.GuardarAsync(new RegistroHabitoTiempo
        {
            NombreHabito = nombreHabito,
            Minutos = min,
            Notas = EntryNotasHabito.Text?.Trim() ?? string.Empty,
            FechaRegistroUtc = DateTime.UtcNow
        }, _session.UsuarioId.Value);

        EntryNuevoHabito.Text = string.Empty;
        EntryMinutos.Text = string.Empty;
        EntryNotasHabito.Text = string.Empty;

        await RefrescarTodoAsync(seleccionarHabito: nombreHabito);
        await DisplayAlertAsync("Sesión guardada", $"Se sumaron {min} min a '{nombreHabito}'.", "OK");
    }

    private async void OnEliminarHabitoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string? habito = ObtenerHabitoSeleccionado();
        if (string.IsNullOrWhiteSpace(habito)) return;

        bool confirmar = await DisplayAlertAsync("Confirmar", $"¿Eliminar el hábito '{habito}' y todos sus registros?", "Sí", "No");
        if (!confirmar) return;

        Guid uid = _session.UsuarioId.Value;
        var aBorrar = _tiempos
            .Where(t => string.Equals(t.NombreHabito.Trim(), habito, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var reg in aBorrar)
            await _repoTiempo.EliminarLogicoAsync(reg.Id, uid);

        await RefrescarTodoAsync();
        await DisplayAlertAsync("Hábito eliminado", $"Se eliminó '{habito}'.", "OK");
    }

    // ==================== LECTURA ====================

    private LibroLectura? ObtenerLibroSeleccionado()
    {
        int idx = PickerLibros.SelectedIndex;
        return (idx >= 0 && idx < _libros.Count) ? _libros[idx] : null;
    }

    private void CargarPickerLibros(Guid? libroPrevioId)
    {
        PickerLibros.ItemsSource = _libros.Select(l => l.Titulo).ToList();

        if (_libros.Count > 0)
        {
            int idx = libroPrevioId.HasValue ? _libros.FindIndex(l => l.Id == libroPrevioId.Value) : 0;
            PickerLibros.SelectedIndex = idx >= 0 ? idx : 0;
        }
        else
        {
            PickerLibros.SelectedIndex = -1;
        }

        ActualizarVistaLibroSeleccionado();
    }

    private void OnLibroChanged(object? sender, EventArgs e)
    {
        ActualizarVistaLibroSeleccionado();
    }

    private void ActualizarVistaLibroSeleccionado()
    {
        var libro = ObtenerLibroSeleccionado();
        if (libro is not null && libro.TotalPaginas > 0)
        {
            int restantes = Math.Max(0, libro.TotalPaginas - libro.PaginasLeidas);
            ProgLectura.Progress = Math.Clamp((double)libro.PaginasLeidas / libro.TotalPaginas, 0.0, 1.0);
            LblLectura.Text = $"{libro.Titulo}: te faltan {restantes} pág. ({libro.PaginasLeidas}/{libro.TotalPaginas})";
        }
        else
        {
            ProgLectura.Progress = 0;
            LblLectura.Text = "Sin libros agregados.";
        }
    }

    private async void OnCrearLibroClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string tit = EntryTituloLibro.Text?.Trim() ?? string.Empty;
        int.TryParse(EntryTotalPaginas.Text, out int tot);
        if (string.IsNullOrWhiteSpace(tit) || tot <= 0)
        {
            await DisplayAlertAsync("Datos incompletos", "Ingresá título y total de páginas mayor a cero.", "OK");
            return;
        }

        var nuevo = new LibroLectura { Titulo = tit, TotalPaginas = tot, PaginasLeidas = 0 };
        await _repoLibros.GuardarAsync(nuevo, _session.UsuarioId.Value);

        EntryTituloLibro.Text = string.Empty;
        EntryTotalPaginas.Text = string.Empty;

        await RefrescarTodoAsync(seleccionarLibroId: nuevo.Id);
        await DisplayAlertAsync("Libro agregado", $"Se agregó '{nuevo.Titulo}' ({tot} páginas).", "OK");
    }

    private async void OnSumarPaginasClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var libro = ObtenerLibroSeleccionado();
        if (libro is null)
        {
            await DisplayAlertAsync("Libro requerido", "Agregá o seleccioná un libro primero.", "OK");
            return;
        }

        int.TryParse(EntryPaginasLeidas.Text, out int paginas);
        if (paginas <= 0)
        {
            await DisplayAlertAsync("Dato inválido", "Ingresá cuántas páginas leíste (mayor a cero).", "OK");
            return;
        }

        libro.PaginasLeidas = Math.Min(libro.TotalPaginas, libro.PaginasLeidas + paginas);
        await _repoLibros.GuardarAsync(libro, _session.UsuarioId.Value);

        EntryPaginasLeidas.Text = string.Empty;
        await RefrescarTodoAsync(seleccionarLibroId: libro.Id);
        await DisplayAlertAsync("Avance guardado", $"'{libro.Titulo}': {libro.PaginasLeidas}/{libro.TotalPaginas} páginas.", "OK");
    }

    private async void OnEliminarLibroClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var libro = ObtenerLibroSeleccionado();
        if (libro is null) return;

        bool confirmar = await DisplayAlertAsync("Confirmar", $"¿Eliminar el libro '{libro.Titulo}'?", "Sí", "No");
        if (!confirmar) return;

        await _repoLibros.EliminarLogicoAsync(libro.Id, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
        await DisplayAlertAsync("Libro eliminado", $"Se eliminó '{libro.Titulo}'.", "OK");
    }
}