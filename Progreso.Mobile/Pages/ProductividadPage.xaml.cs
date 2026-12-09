using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class ProductividadPage : ContentPage
{
    private record ItemHoy(string Tipo, Guid Id, string Texto);

    private readonly LocalDatabaseService _db;
    private readonly MobileSessionService _session;

    private readonly RepositorioSincronizable<TareaTemporal> _repoTareas;
    private readonly RepositorioSincronizable<PasoTarea> _repoPasos;
    private readonly RepositorioSincronizable<RutinaFija> _repoRutinas;
    private readonly RepositorioSincronizable<RegistroRutinaDiaria> _repoRegistros;

    private List<TareaTemporal> _tareas = new();
    private List<PasoTarea> _pasos = new();
    private List<RutinaFija> _rutinas = new();
    private List<RegistroRutinaDiaria> _registros = new();
    private List<ItemHoy> _itemsHoy = new();

    public ProductividadPage(LocalDatabaseService db, MobileSessionService session)
    {
        InitializeComponent();
        _db = db;
        _session = session;

        _repoTareas = new RepositorioSincronizable<TareaTemporal>(_db);
        _repoPasos = new RepositorioSincronizable<PasoTarea>(_db);
        _repoRutinas = new RepositorioSincronizable<RutinaFija>(_db);
        _repoRegistros = new RepositorioSincronizable<RegistroRutinaDiaria>(_db);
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

        _tareas = await _repoTareas.ObtenerActivosAsync(uid);
        _pasos = await _repoPasos.ObtenerActivosAsync(uid);
        _rutinas = await _repoRutinas.ObtenerActivosAsync(uid);
        _registros = await _repoRegistros.ObtenerActivosAsync(uid);

        PickerTareas.ItemsSource = _tareas.Select(t => t.Titulo).ToList();
        if (_tareas.Count > 0 && PickerTareas.SelectedIndex < 0)
            PickerTareas.SelectedIndex = 0;

        CargarHoy();
    }

    private void CargarHoy()
    {
        DateTime hoy = DateTime.Today;
        string diaHoy = ((int)hoy.DayOfWeek).ToString();
        var lista = new List<ItemHoy>();

        foreach (var p in _pasos.Where(x => x.FechaProgramadaUtc.ToLocalTime().Date == hoy).OrderBy(x => x.Orden))
        {
            string tareaTit = _tareas.FirstOrDefault(t => t.Id == p.TareaTemporalId)?.Titulo ?? "Tarea";
            string marca = p.Completado ? "[x]" : "[ ]";
            lista.Add(new ItemHoy("Paso", p.Id, $"{marca} [{tareaTit}] #{p.Orden} {p.Descripcion}"));
        }

        foreach (var r in _rutinas.Where(x => x.DiasSemanaCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Contains(diaHoy)))
        {
            bool hecha = _registros.Any(reg => reg.RutinaFijaId == r.Id && reg.FechaCumplimientoUtc.ToLocalTime().Date == hoy);
            string marca = hecha ? "[x]" : "[ ]";
            lista.Add(new ItemHoy("Rutina", r.Id, $"{marca} Rutina: {r.Titulo}"));
        }

        _itemsHoy = lista;
        CvHoy.ItemsSource = _itemsHoy;
    }

    private async void OnCrearTareaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string titulo = EntryTituloTarea.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(titulo)) return;

        await _repoTareas.GuardarAsync(new TareaTemporal { Titulo = titulo }, _session.UsuarioId.Value);
        EntryTituloTarea.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private async void OnAgregarPasoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || PickerTareas.SelectedIndex < 0) return;
        var tarea = _tareas[PickerTareas.SelectedIndex];
        string desc = EntryDescPaso.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(desc)) return;

        int.TryParse(EntryOrdenPaso.Text, out int orden);
        var paso = new PasoTarea
        {
            TareaTemporalId = tarea.Id,
            Orden = Math.Max(1, orden),
            Descripcion = desc,
            FechaProgramadaUtc = DateTime.SpecifyKind(DatePaso.Date.Value.Date, DateTimeKind.Utc)
        };

        await _repoPasos.GuardarAsync(paso, _session.UsuarioId.Value);
        EntryDescPaso.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private async void OnCrearRutinaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string titulo = EntryTituloRutina.Text?.Trim() ?? string.Empty;
        string dias = EntryDiasCsv.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(dias)) return;

        await _repoRutinas.GuardarAsync(new RutinaFija { Titulo = titulo, DiasSemanaCsv = dias }, _session.UsuarioId.Value);
        EntryTituloRutina.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private async void OnToggleHoyClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || CvHoy.SelectedItem is not ItemHoy sel) return;
        Guid uid = _session.UsuarioId.Value;

        if (sel.Tipo == "Paso")
        {
            var paso = _pasos.FirstOrDefault(p => p.Id == sel.Id);
            if (paso is null) return;
            paso.Completado = !paso.Completado;
            await _repoPasos.GuardarAsync(paso, uid);
        }
        else if (sel.Tipo == "Rutina")
        {
            var existente = _registros.FirstOrDefault(r => r.RutinaFijaId == sel.Id && r.FechaCumplimientoUtc.ToLocalTime().Date == DateTime.Today);
            if (existente is null)
            {
                await _repoRegistros.GuardarAsync(new RegistroRutinaDiaria
                {
                    RutinaFijaId = sel.Id,
                    FechaCumplimientoUtc = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc)
                }, uid);
            }
            else
            {
                await _repoRegistros.EliminarLogicoAsync(existente.Id, uid);
            }
        }

        await RefrescarTodoAsync();
    }
}