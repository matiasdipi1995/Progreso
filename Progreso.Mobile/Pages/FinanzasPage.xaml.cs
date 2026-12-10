using System.Globalization;
using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Core.Services;
using Progreso.Mobile.Services;

namespace Progreso.Mobile.Pages;

public partial class FinanzasPage : ContentPage
{
    private readonly CalculadoraFinancieraService _calc = new();
    private readonly LocalDatabaseService _db;
    private readonly MobileSessionService _session;
    private readonly NotificacionMetaService _notificaciones;

    private readonly RepositorioSincronizable<Billetera> _repoBilleteras;
    private readonly RepositorioSincronizable<MovimientoBilletera> _repoMovimientos;
    private readonly RepositorioSincronizable<MetaAhorro> _repoMetas;

    private List<Billetera> _billeteras = new();
    private List<MovimientoBilletera> _movimientos = new();
    private List<MetaAhorro> _metas = new();
    private Guid? _metaSeleccionadaId;

    private record DiaSemanaItem(DayOfWeek Valor, string Nombre);
    private record MetaItemUi(Guid Id, string Resumen);

    private readonly List<DiaSemanaItem> _diasEspanol = new()
    {
        new(DayOfWeek.Monday, "Lunes"),
        new(DayOfWeek.Tuesday, "Martes"),
        new(DayOfWeek.Wednesday, "Miércoles"),
        new(DayOfWeek.Thursday, "Jueves"),
        new(DayOfWeek.Friday, "Viernes"),
        new(DayOfWeek.Saturday, "Sábado"),
        new(DayOfWeek.Sunday, "Domingo")
    };

    public FinanzasPage(
        LocalDatabaseService db,
        MobileSessionService session,
        NotificacionMetaService notificaciones)
    {
        InitializeComponent();
        _db = db;
        _session = session;
        _notificaciones = notificaciones;

        _repoBilleteras = new RepositorioSincronizable<Billetera>(_db);
        _repoMovimientos = new RepositorioSincronizable<MovimientoBilletera>(_db);
        _repoMetas = new RepositorioSincronizable<MetaAhorro>(_db);

        PickerTipoMovimiento.ItemsSource = Enum.GetNames(typeof(TipoMovimiento));
        PickerTipoMovimiento.SelectedIndex = 0;

        PickerDiaRecordatorio.ItemsSource = _diasEspanol.Select(d => d.Nombre).ToList();
        PickerDiaRecordatorio.SelectedIndex = 4; // Viernes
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

        Guid? prevMovId = ObtenerBilleteraDePicker(PickerBilleteraMov)?.Id;
        Guid? prevMetaId = ObtenerBilleteraDePicker(PickerBilleteraMeta)?.Id;

        _billeteras = await _repoBilleteras.ObtenerActivosAsync(uid);
        _movimientos = await _repoMovimientos.ObtenerActivosAsync(uid);
        _metas = await _repoMetas.ObtenerActivosAsync(uid);

        var nombres = _billeteras.Select(b => b.Nombre).ToList();

        CargarPickerBilleteras(PickerBilleteraMov, nombres, prevMovId);
        CargarPickerBilleteras(PickerBilleteraMeta, nombres, prevMetaId);
        PickerEliminarBilletera.ItemsSource = nombres;

        ActualizarBilleteraMovSeleccionada();
        ActualizarMetas();
    }

    private void CargarPickerBilleteras(Picker picker, List<string> nombres, Guid? idPrevio)
    {
        picker.ItemsSource = nombres;
        if (_billeteras.Count == 0)
        {
            picker.SelectedIndex = -1;
            return;
        }

        int idx = idPrevio.HasValue ? _billeteras.FindIndex(b => b.Id == idPrevio.Value) : 0;
        picker.SelectedIndex = idx >= 0 ? idx : 0;
    }

    private Billetera? ObtenerBilleteraDePicker(Picker picker)
    {
        int idx = picker.SelectedIndex;
        return (idx >= 0 && idx < _billeteras.Count) ? _billeteras[idx] : null;
    }

    private void OnBilleteraMovChanged(object? sender, EventArgs e)
    {
        ActualizarBilleteraMovSeleccionada();
    }

    // ==================== MODAL BILLETERAS ====================

    private void OnAbrirModalBilleteraClicked(object? sender, EventArgs e)
    {
        EntryNombreBilletera.Text = string.Empty;
        EntryTna.Text = string.Empty;
        ModalBilletera.IsVisible = true;
    }

    private void OnCerrarModalBilleteraClicked(object? sender, EventArgs e)
    {
        ModalBilletera.IsVisible = false;
    }

    private async void OnGuardarBilleteraClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        string nombre = EntryNombreBilletera.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync("Dato requerido", "Ingresá un nombre para la billetera.", "OK");
            return;
        }

        decimal.TryParse(EntryTna.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal tna);

        var existente = _billeteras.FirstOrDefault(b =>
            string.Equals(b.Nombre, nombre, StringComparison.OrdinalIgnoreCase));

        bool esActualizacion = existente is not null;
        var billetera = existente ?? new Billetera();
        billetera.Nombre = nombre;
        billetera.TnaPorcentaje = Math.Max(0, tna);

        await _repoBilleteras.GuardarAsync(billetera, _session.UsuarioId.Value);
        ModalBilletera.IsVisible = false;
        await RefrescarTodoAsync();

        await DisplayAlertAsync(
            esActualizacion ? "Billetera actualizada" : "Billetera guardada",
            $"Se guardó '{billetera.Nombre}' (TNA {billetera.TnaPorcentaje:N1}%).",
            "OK");
    }

    private async void OnEliminarBilleteraClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var b = ObtenerBilleteraDePicker(PickerEliminarBilletera);
        if (b is null)
        {
            await DisplayAlertAsync("Billetera requerida", "Seleccioná una billetera para eliminar.", "OK");
            return;
        }

        bool confirmar = await DisplayAlertAsync("Confirmar", $"¿Eliminar la billetera '{b.Nombre}'?", "Sí", "No");
        if (!confirmar) return;

        await _repoBilleteras.EliminarLogicoAsync(b.Id, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
        await DisplayAlertAsync("Eliminada", $"Se eliminó '{b.Nombre}'.", "OK");
    }

    // ==================== MOVIMIENTOS ====================

    private async void OnAgregarMovimientoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var b = ObtenerBilleteraDePicker(PickerBilleteraMov);
        if (b is null)
        {
            await DisplayAlertAsync("Billetera requerida", "Creá o seleccioná una billetera primero.", "OK");
            return;
        }

        if (!decimal.TryParse(EntryMontoMovimiento.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
        {
            await DisplayAlertAsync("Monto inválido", "Ingresá un monto mayor a cero.", "OK");
            return;
        }

        var tipo = Enum.Parse<TipoMovimiento>(PickerTipoMovimiento.SelectedItem?.ToString() ?? nameof(TipoMovimiento.Ingreso));
        DateTime fecha = (DateMovimiento.Date ?? DateTime.Today).Date;

        var mov = new MovimientoBilletera
        {
            BilleteraId = b.Id,
            Tipo = tipo,
            Monto = monto,
            Descripcion = string.IsNullOrWhiteSpace(EntryDescMovimiento.Text) ? tipo.ToString() : EntryDescMovimiento.Text.Trim(),
            FechaMovimientoUtc = DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };

        await _repoMovimientos.GuardarAsync(mov, _session.UsuarioId.Value);
        EntryMontoMovimiento.Text = string.Empty;
        EntryDescMovimiento.Text = string.Empty;
        await RefrescarTodoAsync();

        await DisplayAlertAsync("Movimiento guardado", $"Se registró {tipo} de ${monto:N2} en '{b.Nombre}'.", "OK");
    }

    private void ActualizarBilleteraMovSeleccionada()
    {
        var b = ObtenerBilleteraDePicker(PickerBilleteraMov);
        if (b is null)
        {
            LblResumenBilletera.Text = "Sin billetera seleccionada (creá una abajo).";
            CvMovimientos.ItemsSource = null;
            return;
        }

        var movs = _movimientos
            .Where(m => m.BilleteraId == b.Id)
            .OrderByDescending(m => m.FechaMovimientoUtc)
            .ToList();

        var res = _calc.CalcularEstadoBilletera(b, movs, DateTime.UtcNow);
        LblResumenBilletera.Text =
            $"{b.Nombre} (TNA {b.TnaPorcentaje:N1}%) | Capital: ${res.SaldoCapital:N2} | Total: ${res.SaldoTotal:N2}";

        CvMovimientos.ItemsSource = movs.Select(m => new
        {
            Resumen = $"{m.FechaMovimientoUtc.ToLocalTime():dd/MM} - {m.Tipo}: ${m.Monto:N2} ({m.Descripcion})"
        }).ToList();
    }

    // ==================== METAS DE AHORRO ====================

    private async void OnCrearMetaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var b = ObtenerBilleteraDePicker(PickerBilleteraMeta);
        if (b is null)
        {
            await DisplayAlertAsync("Billetera requerida", "Seleccioná una billetera asociada para la meta.", "OK");
            return;
        }

        string nombre = EntryNombreMeta.Text?.Trim() ?? string.Empty;
        decimal.TryParse(EntryMontoObjetivo.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal objetivo);
        decimal.TryParse(EntryAporteSemanal.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal aporteSem);

        if (string.IsNullOrWhiteSpace(nombre) || objetivo <= 0)
        {
            await DisplayAlertAsync("Datos incompletos", "Ingresá nombre y monto objetivo mayor a cero.", "OK");
            return;
        }

        int diaIdx = PickerDiaRecordatorio.SelectedIndex;
        DayOfWeek dia = (diaIdx >= 0 && diaIdx < _diasEspanol.Count)
            ? _diasEspanol[diaIdx].Valor
            : DayOfWeek.Friday;

        var meta = new MetaAhorro
        {
            Nombre = nombre,
            MontoObjetivo = objetivo,
            BilleteraAsociadaId = b.Id,
            AporteSemanalComprometido = Math.Max(0, aporteSem),
            DiaRecordatorio = dia
        };

        await _repoMetas.GuardarAsync(meta, _session.UsuarioId.Value);

        if (meta.AporteSemanalComprometido > 0)
            await _notificaciones.ProgramarRecordatorioSemanalAsync(meta);

        EntryNombreMeta.Text = string.Empty;
        EntryMontoObjetivo.Text = string.Empty;
        EntryAporteSemanal.Text = string.Empty;
        await RefrescarTodoAsync();

        await DisplayAlertAsync("Meta creada", $"Se creó '{meta.Nombre}' asociada a '{b.Nombre}'.", "OK");
    }

    private void OnMetaSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is MetaItemUi item)
        {
            _metaSeleccionadaId = item.Id;
            ActualizarDetalleMetaSeleccionada();
        }
    }

    private async void OnCumplirSemanalClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || _metas.Count == 0) return;

        var meta = _metas.FirstOrDefault(m => m.Id == _metaSeleccionadaId) ?? _metas.First();
        if (meta.AporteSemanalComprometido <= 0)
        {
            await DisplayAlertAsync("Sin aporte", "Esta meta no tiene configurado un aporte semanal mayor a cero.", "OK");
            return;
        }

        var mov = new MovimientoBilletera
        {
            BilleteraId = meta.BilleteraAsociadaId,
            MetaAhorroId = meta.Id,
            Tipo = TipoMovimiento.Ingreso,
            Monto = meta.AporteSemanalComprometido,
            Descripcion = $"Aporte semanal: {meta.Nombre}",
            FechaMovimientoUtc = DateTime.UtcNow
        };

        meta.UltimoCumplimientoSemanalUtc = DateTime.UtcNow;
        await _repoMovimientos.GuardarAsync(mov, _session.UsuarioId.Value);
        await _repoMetas.GuardarAsync(meta, _session.UsuarioId.Value);
        await RefrescarTodoAsync();

        await DisplayAlertAsync("Aporte registrado", $"Se sumaron ${meta.AporteSemanalComprometido:N2} a '{meta.Nombre}'.", "OK");
    }

    private void ActualizarMetas()
    {
        var items = new List<MetaItemUi>();
        foreach (var m in _metas)
        {
            decimal acum = _movimientos
                .Where(x => x.MetaAhorroId == m.Id && x.Tipo == TipoMovimiento.Ingreso)
                .Sum(x => x.Monto);

            decimal tna = _billeteras.FirstOrDefault(b => b.Id == m.BilleteraAsociadaId)?.TnaPorcentaje ?? 0m;
            var (semanas, fechaEst) = _calc.ProyectarMeta(acum, m.MontoObjetivo, m.AporteSemanalComprometido, tna);
            string proy = semanas == 0 ? "¡Lista!" : semanas < 0 ? "Sin aporte" : $"{semanas} sem (~{fechaEst:dd/MM/yyyy})";

            items.Add(new MetaItemUi(m.Id, $"{m.Nombre}: ${acum:N0}/${m.MontoObjetivo:N0} - {proy}"));
        }

        CvMetas.ItemsSource = items;
        ActualizarDetalleMetaSeleccionada();
    }

    private void ActualizarDetalleMetaSeleccionada()
    {
        var meta = _metas.FirstOrDefault(m => m.Id == _metaSeleccionadaId) ?? _metas.FirstOrDefault();
        if (meta is not null)
        {
            decimal acum = _movimientos
                .Where(x => x.MetaAhorroId == meta.Id && x.Tipo == TipoMovimiento.Ingreso)
                .Sum(x => x.Monto);

            double prog = meta.MontoObjetivo <= 0 ? 1.0 : Math.Clamp((double)(acum / meta.MontoObjetivo), 0.0, 1.0);
            ProgMeta.Progress = prog;
            LblDetalleMeta.Text = $"{meta.Nombre}: ${acum:N2} de ${meta.MontoObjetivo:N2} ({prog * 100:N1}%)";
        }
        else
        {
            ProgMeta.Progress = 0;
            LblDetalleMeta.Text = "Sin metas registradas.";
        }
    }
}