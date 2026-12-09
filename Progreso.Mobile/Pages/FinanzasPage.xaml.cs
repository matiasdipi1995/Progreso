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

        PickerDiaRecordatorio.ItemsSource = Enum.GetNames(typeof(DayOfWeek));
        PickerDiaRecordatorio.SelectedIndex = (int)DayOfWeek.Friday;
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

        _billeteras = await _repoBilleteras.ObtenerActivosAsync(uid);
        _movimientos = await _repoMovimientos.ObtenerActivosAsync(uid);
        _metas = await _repoMetas.ObtenerActivosAsync(uid);

        PickerBilleteras.ItemsSource = _billeteras.Select(b => b.Nombre).ToList();
        if (_billeteras.Count > 0 && PickerBilleteras.SelectedIndex < 0)
            PickerBilleteras.SelectedIndex = 0;

        ActualizarBilleteraSeleccionada();
        ActualizarMetas();
    }

    private Billetera? ObtenerBilleteraActual()
    {
        int idx = PickerBilleteras.SelectedIndex;
        return (idx >= 0 && idx < _billeteras.Count) ? _billeteras[idx] : null;
    }

    private void OnBilleteraChanged(object? sender, EventArgs e)
    {
        var b = ObtenerBilleteraActual();
        if (b is not null)
        {
            EntryNombreBilletera.Text = b.Nombre;
            EntryTna.Text = b.TnaPorcentaje.ToString(CultureInfo.InvariantCulture);
        }
        ActualizarBilleteraSeleccionada();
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

        var actual = ObtenerBilleteraActual();
        if (actual is null || !string.Equals(actual.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
            actual = new Billetera();

        actual.Nombre = nombre;
        actual.TnaPorcentaje = Math.Max(0, tna);

        await _repoBilleteras.GuardarAsync(actual, _session.UsuarioId.Value);
        await RefrescarTodoAsync();
    }

    private async void OnAgregarMovimientoClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var b = ObtenerBilleteraActual();
        if (b is null)
        {
            await DisplayAlertAsync("Billetera requerida", "Creá o seleccioná una billetera.", "OK");
            return;
        }

        if (!decimal.TryParse(EntryMontoMovimiento.Text?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
        {
            await DisplayAlertAsync("Monto inválido", "Ingresá un monto mayor a cero.", "OK");
            return;
        }

        var tipo = Enum.Parse<TipoMovimiento>(PickerTipoMovimiento.SelectedItem?.ToString() ?? nameof(TipoMovimiento.Ingreso));
        var mov = new MovimientoBilletera
        {
            BilleteraId = b.Id,
            Tipo = tipo,
            Monto = monto,
            Descripcion = string.IsNullOrWhiteSpace(EntryDescMovimiento.Text) ? tipo.ToString() : EntryDescMovimiento.Text.Trim(),
            FechaMovimientoUtc = DateTime.SpecifyKind(DateMovimiento.Date.Value.Date, DateTimeKind.Utc)
        };

        await _repoMovimientos.GuardarAsync(mov, _session.UsuarioId.Value);
        EntryMontoMovimiento.Text = string.Empty;
        EntryDescMovimiento.Text = string.Empty;
        await RefrescarTodoAsync();
    }

    private void ActualizarBilleteraSeleccionada()
    {
        var b = ObtenerBilleteraActual();
        if (b is null)
        {
            LblResumenBilletera.Text = "Sin billetera seleccionada";
            CvMovimientos.ItemsSource = null;
            return;
        }

        var movs = _movimientos
            .Where(m => m.BilleteraId == b.Id)
            .OrderByDescending(m => m.FechaMovimientoUtc)
            .ToList();

        var res = _calc.CalcularEstadoBilletera(b, movs, DateTime.UtcNow);
        LblResumenBilletera.Text =
            $"{b.Nombre} (TNA {b.TnaPorcentaje:N1}%) | Capital: ${res.SaldoCapital:N2} | Int: ${res.InteresesAcumulados:N2} | Total: ${res.SaldoTotal:N2}";

        CvMovimientos.ItemsSource = movs.Select(m => new
        {
            Resumen = $"{m.FechaMovimientoUtc.ToLocalTime():dd/MM} - {m.Tipo}: ${m.Monto:N2} ({m.Descripcion})"
        }).ToList();
    }

    private async void OnCrearMetaClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue) return;
        var b = ObtenerBilleteraActual();
        if (b is null)
        {
            await DisplayAlertAsync("Billetera requerida", "Seleccioná una billetera asociada.", "OK");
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

        var dia = Enum.Parse<DayOfWeek>(PickerDiaRecordatorio.SelectedItem?.ToString() ?? nameof(DayOfWeek.Friday));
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
    }

    private async void OnCumplirSemanalClicked(object? sender, EventArgs e)
    {
        if (!_session.UsuarioId.HasValue || _metas.Count == 0) return;
        var meta = _metas.First();
        if (meta.AporteSemanalComprometido <= 0) return;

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
    }

    private void ActualizarMetas()
    {
        var items = new List<object>();
        foreach (var m in _metas)
        {
            decimal acum = _movimientos
                .Where(x => x.MetaAhorroId == m.Id && x.Tipo == TipoMovimiento.Ingreso)
                .Sum(x => x.Monto);

            decimal tna = _billeteras.FirstOrDefault(b => b.Id == m.BilleteraAsociadaId)?.TnaPorcentaje ?? 0m;
            var (semanas, fechaEst) = _calc.ProyectarMeta(acum, m.MontoObjetivo, m.AporteSemanalComprometido, tna);
            string proy = semanas == 0 ? "¡Lista!" : semanas < 0 ? "Sin aporte" : $"{semanas} sem (~{fechaEst:dd/MM/yyyy})";

            items.Add(new
            {
                Resumen = $"{m.Nombre}: ${acum:N0}/${m.MontoObjetivo:N0} - {proy}"
            });
        }

        CvMetas.ItemsSource = items;

        if (_metas.Count > 0)
        {
            var primera = _metas.First();
            decimal acum = _movimientos
                .Where(x => x.MetaAhorroId == primera.Id && x.Tipo == TipoMovimiento.Ingreso)
                .Sum(x => x.Monto);

            double prog = primera.MontoObjetivo <= 0 ? 1.0 : Math.Clamp((double)(acum / primera.MontoObjetivo), 0.0, 1.0);
            ProgMeta.Progress = prog;
            LblDetalleMeta.Text = $"{primera.Nombre}: ${acum:N2} de ${primera.MontoObjetivo:N2} ({prog * 100:N1}%)";
        }
        else
        {
            ProgMeta.Progress = 0;
            LblDetalleMeta.Text = "Sin metas registradas.";
        }
    }
}