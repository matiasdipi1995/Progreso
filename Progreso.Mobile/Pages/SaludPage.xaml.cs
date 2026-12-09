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

    public async Task RefrescarTodoAsync()
    {
        if (!_session.UsuarioId.HasValue) return;
        Guid uid = _session.UsuarioId.Value;

        _perfil = (await _repoPerfiles.ObtenerActivosAsync(uid)).OrderByDescending(p => p.UltimaModificacionUtc).FirstOrDefault();
        _pesos = (await _repoPesos.ObtenerActivosAsync(uid)).OrderByDescending(p => p.FechaRegistroUtc).ToList();
        _tiempos = (await _repoTiempo.ObtenerActivosAsync(uid)).OrderByDescending(t => t.FechaRegistroUtc).ToList();
        _libros = (await _repoLibros.ObtenerActivosAsync(uid)).OrderBy(l => l.Titulo).ToList();

        ActualizarSalud();
        ActualizarTiempo();
        ActualizarLectura();
    }

    private static double ParseDouble(string? txt)
    {
        double.TryParse(txt?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double val);
        return val;
    }

    private async void OnGuardarPerfilClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        double alt = ParseDouble(EntryAltura.Text);
        double ini = ParseDouble(EntryPesoInicial.Text);
        double obj = ParseDouble(EntryPesoObjetivo.Text);
        if (alt <= 0 || ini <= 0) return;

        _perfil ??= new PerfilSalud();
        _perfil.AlturaCm = alt;
        _perfil.PesoInicialKg = ini;
        _perfil.PesoObjetivoKg = obj;

        await _repoPerfiles.GuardarAsync(_perfil, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
    }

    private async void OnRegistrarPesoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        double actual = ParseDouble(EntryPesoActual.Text);
        if (actual <= 0) return;

        await _repoPesos.GuardarAsync(new RegistroPeso { PesoKg = actual, FechaRegistroUtc = DateTime.UtcNow }, _session.UsuarioId.Value);
        EntryPesoActual.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private void ActualizarSalud()
    {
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

    private async void OnRegistrarTiempoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        int.TryParse(EntryMinutos.Text, out int min);
        if (min <= 0) return;

        await _repoTiempo.GuardarAsync(new RegistroHabitoTiempo
        {
            NombreHabito = string.IsNullOrWhiteSpace(EntryHabito.Text) ? "Meditación" : EntryHabito.Text.Trim(),
            Minutos = min,
            Notas = EntryNotasHabito.Text?.Trim() ?? string.Empty,
            FechaRegistroUtc = DateTime.UtcNow
        }, _session.UsuarioId.Value);

        EntryMinutos.Text = string.Empty;
        EntryNotasHabito.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private void ActualizarTiempo()
    {
        int total = _tiempos.Sum(t => t.Minutos);
        int record = _tiempos.Count > 0 ? _tiempos.Max(t => t.Minutos) : 0;
        LblResumenTiempo.Text = $"Acumulado: {total} min | Récord: {record} min";
    }

    private async void OnCrearLibroClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string tit = EntryTituloLibro.Text?.Trim() ?? string.Empty;
        int.TryParse(EntryTotalPaginas.Text, out int tot);
        if (string.IsNullOrWhiteSpace(tit) || tot <= 0) return;

        await _repoLibros.GuardarAsync(new LibroLectura { Titulo = tit, TotalPaginas = tot, PaginasLeidas = 0 }, _session.UsuarioId.Value);
        EntryTituloLibro.Text = string.Empty;
        EntryTotalPaginas.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private async void OnSumarTresPaginasClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || _libros.Count == 0) return;
        var libro = _libros.First();
        libro.PaginasLeidas = Math.Min(libro.TotalPaginas, libro.PaginasLeidas + 3);
        await _repoLibros.GuardarAsync(libro, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
    }

    private void ActualizarLectura()
    {
        var libro = _libros.FirstOrDefault();
        if (libro is not null && libro.TotalPaginas > 0)
        {
            int restantes = Math.Max(0, libro.TotalPaginas - libro.PaginasLeidas);
            ProgLectura.Progress = Math.Clamp((double)libro.PaginasLeidas / libro.TotalPaginas, 0.0, 1.0);
            LblLectura.Text = $"{libro.Titulo}: te faltan {restantes} páginas ({libro.PaginasLeidas}/{libro.TotalPaginas})";
        }
        else
        {
            ProgLectura.Progress = 0;
            LblLectura.Text = "Sin libros agregados.";
        }
    }
}