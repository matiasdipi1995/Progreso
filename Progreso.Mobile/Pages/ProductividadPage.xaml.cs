using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class ProductividadPage : ContentPage
{
    private record ItemHoy(string Tipo, Guid Id, string Texto);
    private record ItemPasoUi(Guid Id, string Texto);
    private record ItemRutinaUi(Guid Id, string Texto);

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

    // Por defecto: Lunes a Viernes activos (1..5)
    private readonly HashSet<int> _diasSeleccionados = new() { 1, 2, 3, 4, 5 };

    public ProductividadPage(LocalDatabaseService db, MobileSessionService session)
    {
        InitializeComponent();
        _db = db;
        _session = session;

        _repoTareas = new RepositorioSincronizable<TareaTemporal>(_db);
        _repoPasos = new RepositorioSincronizable<PasoTarea>(_db);
        _repoRutinas = new RepositorioSincronizable<RutinaFija>(_db);
        _repoRegistros = new RepositorioSincronizable<RegistroRutinaDiaria>(_db);

        ActualizarColoresDias();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefrescarTodoAsync();
    }

    public async Task RefrescarTodoAsync(Guid? seleccionarTareaId = null)
    {
        if (!_session.UsuarioId.HasValue) return;
        Guid uid = _session.UsuarioId.Value;

        Guid? tareaPreviaId = seleccionarTareaId ?? ObtenerTareaActual()?.Id;

        _tareas = await _repoTareas.ObtenerActivosAsync(uid);
        _pasos = await _repoPasos.ObtenerActivosAsync(uid);
        _rutinas = await _repoRutinas.ObtenerActivosAsync(uid);
        _registros = await _repoRegistros.ObtenerActivosAsync(uid);

        PickerTareas.ItemsSource = _tareas.Select(t => t.Titulo).ToList();
        if (_tareas.Count > 0)
        {
            int idx = tareaPreviaId.HasValue ? _tareas.FindIndex(t => t.Id == tareaPreviaId.Value) : 0;
            PickerTareas.SelectedIndex = idx >= 0 ? idx : 0;
        }
        else
        {
            PickerTareas.SelectedIndex = -1;
        }

        CargarHoy();
        CargarPasosDeTareaActual();
        CargarRutinas();
        SugerirSiguienteOrden();
    }

    private TareaTemporal? ObtenerTareaActual()
    {
        int idx = PickerTareas.SelectedIndex;
        return (idx >= 0 && idx < _tareas.Count) ? _tareas[idx] : null;
    }

    // ==================== HOY ====================

    private void CargarHoy()
    {
        DateTime hoy = DateTime.Today;
        string diaHoy = ((int)hoy.DayOfWeek).ToString();
        var lista = new List<ItemHoy>();

        foreach (var p in _pasos.Where(x => x.FechaProgramadaUtc.Date == hoy).OrderBy(x => x.Orden))
        {
            string tareaTit = _tareas.FirstOrDefault(t => t.Id == p.TareaTemporalId)?.Titulo ?? "Tarea";
            string marca = p.Completado ? "✅" : "⬜";
            lista.Add(new ItemHoy("Paso", p.Id, $"{marca} [{tareaTit}] #{p.Orden} {p.Descripcion}"));
        }

        foreach (var r in _rutinas.Where(x => x.DiasSemanaCsv
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Contains(diaHoy)))
        {
            bool hecha = _registros.Any(reg => reg.RutinaFijaId == r.Id && reg.FechaCumplimientoUtc.Date == hoy);
            string marca = hecha ? "✅" : "⬜";
            lista.Add(new ItemHoy("Rutina", r.Id, $"{marca} Rutina: {r.Titulo}"));
        }

        CvHoy.ItemsSource = lista;
    }

    private async void OnToggleHoyClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || CvHoy.SelectedItem is not ItemHoy sel)
        {
            await DisplayAlertAsync("Selección requerida", "Tocá un ítem de la lista de Hoy primero.", "OK");
            return;
        }

        Guid uid = _session.UsuarioId.Value;

        if (sel.Tipo == "Paso")
        {
            var paso = _pasos.FirstOrDefault(p => p.Id == sel.Id);
            if (paso is null) return;
            paso.Completado = !paso.Completado;
            await _repoPasos.GuardarAsync(paso, uid);
            await ActualizarEstadoTareaPadreAsync(paso.TareaTemporalId, uid);
        }
        else if (sel.Tipo == "Rutina")
        {
            var existente = _registros.FirstOrDefault(r => r.RutinaFijaId == sel.Id && r.FechaCumplimientoUtc.Date == DateTime.Today);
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

    // ==================== TAREAS Y PASOS ====================

    private void OnTareaChanged(object? sender, EventArgs e)
    {
        CargarPasosDeTareaActual();
        SugerirSiguienteOrden();
    }

    private void SugerirSiguienteOrden()
    {
        var tarea = ObtenerTareaActual();
        int siguiente = 1;
        if (tarea is not null)
        {
            var pasosDeTarea = _pasos.Where(p => p.TareaTemporalId == tarea.Id).ToList();
            if (pasosDeTarea.Count > 0)
                siguiente = pasosDeTarea.Max(p => p.Orden) + 1;
        }

        EntryOrdenPaso.Text = siguiente.ToString();
    }

    private void CargarPasosDeTareaActual()
    {
        var tarea = ObtenerTareaActual();
        if (tarea is null)
        {
            CvPasos.ItemsSource = null;
            return;
        }

        CvPasos.ItemsSource = _pasos
            .Where(p => p.TareaTemporalId == tarea.Id)
            .OrderBy(p => p.Orden)
            .Select(p => new ItemPasoUi(
                p.Id,
                $"{(p.Completado ? "✅" : "⬜")} #{p.Orden} {p.Descripcion} ({p.FechaProgramadaUtc:dd/MM})"))
            .ToList();
    }

    private async void OnCrearTareaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string titulo = EntryTituloTarea.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(titulo))
        {
            await DisplayAlertAsync("Dato requerido", "Ingresá un título para la tarea.", "OK");
            return;
        }

        var nueva = new TareaTemporal { Titulo = titulo, Completada = false };
        await _repoTareas.GuardarAsync(nueva, _session.UsuarioId.Value);
        EntryTituloTarea.Text = string.Empty;

        await RefrescarTodoAsync(nueva.Id);
        await DisplayAlertAsync("Tarea creada", $"Se creó '{nueva.Titulo}'. Ya podés agregarle pasos.", "OK");
    }

    private async void OnEliminarTareaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var tarea = ObtenerTareaActual();
        if (tarea is null) return;

        bool confirmar = await DisplayAlertAsync("Confirmar", $"¿Eliminar '{tarea.Titulo}' y todos sus pasos?", "Sí", "No");
        if (!confirmar) return;

        Guid uid = _session.UsuarioId.Value;
        foreach (var paso in _pasos.Where(p => p.TareaTemporalId == tarea.Id).ToList())
            await _repoPasos.EliminarLogicoAsync(paso.Id, uid);

        await _repoTareas.EliminarLogicoAsync(tarea.Id, uid);
        await RefrescarTodoAsync();
    }

    private async void OnAgregarPasoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var tarea = ObtenerTareaActual();
        if (tarea is null)
        {
            await DisplayAlertAsync("Tarea requerida", "Creá o seleccioná una tarea primero.", "OK");
            return;
        }

        string desc = EntryDescPaso.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(desc))
        {
            await DisplayAlertAsync("Dato requerido", "Ingresá la descripción del paso.", "OK");
            return;
        }

        int.TryParse(EntryOrdenPaso.Text, out int orden);
        DateTime fecha = (DatePaso.Date ?? DateTime.Today).Date;

        var paso = new PasoTarea
        {
            TareaTemporalId = tarea.Id,
            Orden = Math.Max(1, orden),
            Descripcion = desc,
            FechaProgramadaUtc = DateTime.SpecifyKind(fecha, DateTimeKind.Utc),
            Completado = false
        };

        await _repoPasos.GuardarAsync(paso, _session.UsuarioId.Value);
        EntryDescPaso.Text = string.Empty;
        await RefrescarTodoAsync(tarea.Id);
    }

    private async void OnTogglePasoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || CvPasos.SelectedItem is not ItemPasoUi sel)
        {
            await DisplayAlertAsync("Paso requerido", "Tocá un paso de la lista primero.", "OK");
            return;
        }

        var paso = _pasos.FirstOrDefault(p => p.Id == sel.Id);
        if (paso is null) return;

        paso.Completado = !paso.Completado;
        await _repoPasos.GuardarAsync(paso, _session.UsuarioId.Value);
        await ActualizarEstadoTareaPadreAsync(paso.TareaTemporalId, _session.UsuarioId.Value);
        await RefrescarTodoAsync(paso.TareaTemporalId);
    }

    private async void OnEliminarPasoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || CvPasos.SelectedItem is not ItemPasoUi sel) return;

        bool confirmar = await DisplayAlertAsync("Confirmar", "¿Eliminar el paso seleccionado?", "Sí", "No");
        if (!confirmar) return;

        await _repoPasos.EliminarLogicoAsync(sel.Id, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
    }

    private async Task ActualizarEstadoTareaPadreAsync(Guid tareaId, Guid uid)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == tareaId);
        var pasosTarea = _pasos.Where(p => p.TareaTemporalId == tareaId).ToList();
        if (tarea is null || pasosTarea.Count == 0) return;

        tarea.Completada = pasosTarea.All(p => p.Completado);
        await _repoTareas.GuardarAsync(tarea, uid);
    }

    // ==================== RUTINAS FIJAS ====================

    private void OnDiaClicked(object? sender, EventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.CommandParameter?.ToString(), out int dia))
        {
            if (!_diasSeleccionados.Remove(dia))
                _diasSeleccionados.Add(dia);

            ActualizarColoresDias();
        }
    }

    private void ActualizarColoresDias()
    {
        Button[] botones = { BtnDia0, BtnDia1, BtnDia2, BtnDia3, BtnDia4, BtnDia5, BtnDia6 };
        for (int i = 0; i < botones.Length; i++)
        {
            bool activo = _diasSeleccionados.Contains(i);
            botones[i].BackgroundColor = activo ? Color.FromArgb("#512BD4") : Color.FromArgb("#E0E0E0");
            botones[i].TextColor = activo ? Colors.White : Color.FromArgb("#222222");
        }
    }

    private async void OnCrearRutinaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string titulo = EntryTituloRutina.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(titulo))
        {
            await DisplayAlertAsync("Dato requerido", "Ingresá un título para la rutina.", "OK");
            return;
        }

        if (_diasSeleccionados.Count == 0)
        {
            await DisplayAlertAsync("Días requeridos", "Seleccioná al menos un día de la semana.", "OK");
            return;
        }

        string diasCsv = string.Join(",", _diasSeleccionados.OrderBy(d => d));
        await _repoRutinas.GuardarAsync(new RutinaFija { Titulo = titulo, DiasSemanaCsv = diasCsv }, _session.UsuarioId.Value);

        EntryTituloRutina.Text = string.Empty;
        await RefrescarTodoAsync();
        await DisplayAlertAsync("Rutina guardada", $"Se creó '{titulo}' ({FormatearDiasCsv(diasCsv)}).", "OK");
    }

    private async void OnEliminarRutinaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || CvRutinas.SelectedItem is not ItemRutinaUi sel)
        {
            await DisplayAlertAsync("Rutina requerida", "Tocá una rutina de la lista primero.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync("Confirmar", "¿Eliminar la rutina seleccionada?", "Sí", "No");
        if (!confirmar) return;

        await _repoRutinas.EliminarLogicoAsync(sel.Id, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
    }

    private void CargarRutinas()
    {
        CvRutinas.ItemsSource = _rutinas
            .Select(r => new ItemRutinaUi(r.Id, $"{r.Titulo} ({FormatearDiasCsv(r.DiasSemanaCsv)})"))
            .ToList();
    }

    private static string FormatearDiasCsv(string csv)
    {
        string[] nombres = { "Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb" };
        var partes = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out int d) && d is >= 0 and <= 6 ? nombres[d] : s);
        return string.Join(", ", partes);
    }
}