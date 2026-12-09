using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Core.Services;
using Progreso.Desktop.Services;

namespace Progreso.Desktop
{
    public partial class UcFinanzas : UserControl
    {
        private readonly CalculadoraFinancieraService _calculadora = new();
        private LocalDatabaseService? _dbService;
        private SesionLocalService? _sesionService;

        private RepositorioSincronizable<Billetera>? _repoBilleteras;
        private RepositorioSincronizable<MovimientoBilletera>? _repoMovimientos;
        private RepositorioSincronizable<MetaAhorro>? _repoMetas;

        private readonly NumericUpDown _fallbackNumTna = new() { Minimum = 0, Maximum = 500, DecimalPlaces = 2 };
        private readonly NumericUpDown _fallbackNumAporteSemanal = new() { Minimum = 0, Maximum = 100000000, DecimalPlaces = 2 };

        private List<Billetera> _billeteras = new();
        private List<MovimientoBilletera> _movimientos = new();
        private List<MetaAhorro> _metas = new();

        private NumericUpDown NumTnaControl => BuscarNumericUpDown("numTna", _fallbackNumTna);
        private NumericUpDown NumAporteSemanalControl => BuscarNumericUpDown("numAporteSemanal", _fallbackNumAporteSemanal);

        public UcFinanzas()
        {
            InitializeComponent();
            ConfigurarCombosIniciales();
        }

        public async Task InicializarAsync(LocalDatabaseService dbService, SesionLocalService sesionService)
        {
            _dbService = dbService;
            _sesionService = sesionService;

            _repoBilleteras = new RepositorioSincronizable<Billetera>(_dbService);
            _repoMovimientos = new RepositorioSincronizable<MovimientoBilletera>(_dbService);
            _repoMetas = new RepositorioSincronizable<MetaAhorro>(_dbService);

            await RefrescarTodoAsync();
        }

        private NumericUpDown BuscarNumericUpDown(string nombre, NumericUpDown respaldo)
        {
            var encontrados = Controls.Find(nombre, searchAllChildren: true);
            return encontrados.OfType<NumericUpDown>().FirstOrDefault() ?? respaldo;
        }

        private void ConfigurarCombosIniciales()
        {
            cmbTipoMovimiento.DataSource = Enum.GetValues(typeof(TipoMovimiento));
            cmbDiaRecordatorio.DataSource = Enum.GetValues(typeof(DayOfWeek));
        }

        public async Task RefrescarTodoAsync()
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoBilleteras is null || _repoMovimientos is null || _repoMetas is null)
                return;

            Guid usuarioId = sesion.UsuarioId;
            Guid? billeteraSeleccionadaId = (cmbBilleteras.SelectedItem as Billetera)?.Id;

            _billeteras = await _repoBilleteras.ObtenerActivosAsync(usuarioId);
            _movimientos = await _repoMovimientos.ObtenerActivosAsync(usuarioId);
            _metas = await _repoMetas.ObtenerActivosAsync(usuarioId);

            cmbBilleteras.DisplayMember = nameof(Billetera.Nombre);
            cmbBilleteras.ValueMember = nameof(Billetera.Id);
            cmbBilleteras.DataSource = null;
            cmbBilleteras.DataSource = _billeteras;

            if (billeteraSeleccionadaId.HasValue)
            {
                var previa = _billeteras.FirstOrDefault(b => b.Id == billeteraSeleccionadaId.Value);
                if (previa is not null)
                    cmbBilleteras.SelectedItem = previa;
            }

            ActualizarVistaBilletera();
            ActualizarVistaMetas();
        }

        private Billetera? ObtenerBilleteraActual() => cmbBilleteras.SelectedItem as Billetera;

        private void cmbBilleteras_SelectedIndexChanged(object? sender, EventArgs e)
        {
            var billetera = ObtenerBilleteraActual();
            var numTnaCtrl = NumTnaControl;

            if (billetera is not null)
            {
                txtNombreBilletera.Text = billetera.Nombre;
                numTnaCtrl.Value = Math.Clamp(billetera.TnaPorcentaje, numTnaCtrl.Minimum, numTnaCtrl.Maximum);
            }
            ActualizarVistaBilletera();
        }

        private async void btnGuardarBilletera_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoBilleteras is null) return;

            string nombre = txtNombreBilletera.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresá un nombre para la billetera.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var billetera = ObtenerBilleteraActual();
            if (billetera is null || (!string.Equals(billetera.Nombre, nombre, StringComparison.OrdinalIgnoreCase)
                && MessageBox.Show("¿Querés crear una billetera nueva con este nombre? Elegí 'No' para renombrar la actual.",
                    "Nueva o editar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes))
            {
                billetera = new Billetera();
            }

            billetera.Nombre = nombre;
            billetera.TnaPorcentaje = NumTnaControl.Value;

            await _repoBilleteras.GuardarAsync(billetera, sesion.UsuarioId);
            await RefrescarTodoAsync();
            cmbBilleteras.SelectedItem = _billeteras.FirstOrDefault(b => b.Id == billetera.Id);
        }

        private async void btnAgregarMovimiento_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var billetera = ObtenerBilleteraActual();
            if (sesion is null || _repoMovimientos is null) return;

            if (billetera is null)
            {
                MessageBox.Show("Primero seleccioná o creá una billetera.", "Billetera requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numMontoMovimiento.Value <= 0)
            {
                MessageBox.Show("El monto debe ser mayor a cero.", "Monto inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tipo = (TipoMovimiento)(cmbTipoMovimiento.SelectedItem ?? TipoMovimiento.Ingreso);
            DateTime fechaUtc = DateTime.SpecifyKind(dtpFechaMovimiento.Value.Date, DateTimeKind.Utc);

            var mov = new MovimientoBilletera
            {
                BilleteraId = billetera.Id,
                Tipo = tipo,
                Monto = numMontoMovimiento.Value,
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcionMovimiento.Text)
                    ? (tipo == TipoMovimiento.Ingreso ? "Ingreso libre" : "Egreso libre")
                    : txtDescripcionMovimiento.Text.Trim(),
                FechaMovimientoUtc = fechaUtc
            };

            await _repoMovimientos.GuardarAsync(mov, sesion.UsuarioId);
            txtDescripcionMovimiento.Clear();
            numMontoMovimiento.Value = 0;

            await RefrescarTodoAsync();
        }

        private void ActualizarVistaBilletera()
        {
            var billetera = ObtenerBilleteraActual();
            if (billetera is null)
            {
                lblResumenBilletera.Text = "Sin billetera seleccionada";
                dgvMovimientos.DataSource = null;
                return;
            }

            var movsBilletera = _movimientos
                .Where(m => m.BilleteraId == billetera.Id)
                .OrderByDescending(m => m.FechaMovimientoUtc)
                .ToList();

            ResumenBilletera resumen = _calculadora.CalcularEstadoBilletera(
                billetera,
                movsBilletera,
                DateTime.UtcNow);

            lblResumenBilletera.Text =
                $"{billetera.Nombre} (TNA {billetera.TnaPorcentaje:N1}%) | " +
                $"Capital: ${resumen.SaldoCapital:N2} | " +
                $"Intereses: ${resumen.InteresesAcumulados:N2} | " +
                $"Total: ${resumen.SaldoTotal:N2}";

            dgvMovimientos.DataSource = movsBilletera.Select(m => new
            {
                Fecha = m.FechaMovimientoUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                Tipo = m.Tipo.ToString(),
                Monto = $"${m.Monto:N2}",
                m.Descripcion,
                Carencia = m.Tipo == TipoMovimiento.Ingreso && (DateTime.UtcNow.Date - m.FechaMovimientoUtc.Date).TotalDays < 3
                    ? "En carencia (3d)"
                    : "Activo"
            }).ToList();
        }

        private async void btnCrearMeta_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var billetera = ObtenerBilleteraActual();
            if (sesion is null || _repoMetas is null) return;

            string nombreMeta = txtNombreMeta.Text.Trim();
            if (string.IsNullOrWhiteSpace(nombreMeta) || numMontoObjetivo.Value <= 0)
            {
                MessageBox.Show("Ingresá un nombre y un monto objetivo mayor a cero.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (billetera is null)
            {
                MessageBox.Show("Seleccioná una billetera asociada para la meta.", "Billetera requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var meta = new MetaAhorro
            {
                Nombre = nombreMeta,
                MontoObjetivo = numMontoObjetivo.Value,
                BilleteraAsociadaId = billetera.Id,
                AporteSemanalComprometido = NumAporteSemanalControl.Value,
                DiaRecordatorio = (DayOfWeek)(cmbDiaRecordatorio.SelectedItem ?? DayOfWeek.Friday)
            };

            await _repoMetas.GuardarAsync(meta, sesion.UsuarioId);
            txtNombreMeta.Clear();
            numMontoObjetivo.Value = 0;
            NumAporteSemanalControl.Value = 0;

            await RefrescarTodoAsync();
        }

        private async void btnCumplirSemanal_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoMovimientos is null || _repoMetas is null) return;
            if (dgvMetas.CurrentRow?.DataBoundItem is null) return;

            string? nombreSeleccionado = dgvMetas.CurrentRow.Cells["Meta"]?.Value?.ToString();
            var meta = _metas.FirstOrDefault(m => m.Nombre == nombreSeleccionado);
            if (meta is null || meta.AporteSemanalComprometido <= 0) return;

            var movAporte = new MovimientoBilletera
            {
                BilleteraId = meta.BilleteraAsociadaId,
                MetaAhorroId = meta.Id,
                Tipo = TipoMovimiento.Ingreso,
                Monto = meta.AporteSemanalComprometido,
                Descripcion = $"Aporte semanal meta: {meta.Nombre}",
                FechaMovimientoUtc = DateTime.UtcNow
            };

            meta.UltimoCumplimientoSemanalUtc = DateTime.UtcNow;

            await _repoMovimientos.GuardarAsync(movAporte, sesion.UsuarioId);
            await _repoMetas.GuardarAsync(meta, sesion.UsuarioId);

            await RefrescarTodoAsync();
            MessageBox.Show($"Se sumaron ${meta.AporteSemanalComprometido:N2} a la meta '{meta.Nombre}'.",
                "Hábito semanal cumplido", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarVistaMetas()
        {
            var filas = new List<object>();

            foreach (var meta in _metas)
            {
                var billetera = _billeteras.FirstOrDefault(b => b.Id == meta.BilleteraAsociadaId);
                decimal aportesDirectos = _movimientos
                    .Where(m => m.MetaAhorroId == meta.Id && m.Tipo == TipoMovimiento.Ingreso)
                    .Sum(m => m.Monto);

                decimal tna = billetera?.TnaPorcentaje ?? 0m;
                var (semanas, fechaEstimada) = _calculadora.ProyectarMeta(
                    aportesDirectos,
                    meta.MontoObjetivo,
                    meta.AporteSemanalComprometido,
                    tna);

                decimal porcentaje = meta.MontoObjetivo <= 0
                    ? 100m
                    : Math.Clamp((aportesDirectos / meta.MontoObjetivo) * 100m, 0m, 100m);

                string textoPlazo = semanas == 0
                    ? "¡Completada!"
                    : semanas < 0
                        ? "Sin aporte ni TNA"
                        : $"{semanas} sem ({fechaEstimada:dd/MM/yyyy})";

                filas.Add(new
                {
                    Meta = meta.Nombre,
                    Actual = $"${aportesDirectos:N2}",
                    Objetivo = $"${meta.MontoObjetivo:N2}",
                    Avance = $"{porcentaje:N1}%",
                    Proyeccion = textoPlazo
                });
            }

            dgvMetas.DataSource = filas;

            if (_metas.Count > 0)
            {
                var primera = _metas.First();
                var bill = _billeteras.FirstOrDefault(b => b.Id == primera.BilleteraAsociadaId);
                decimal acum = _movimientos
                    .Where(m => m.MetaAhorroId == primera.Id && m.Tipo == TipoMovimiento.Ingreso)
                    .Sum(m => m.Monto);

                int prog = metaPorcentajeInt(acum, primera.MontoObjetivo);
                prgMetaSeleccionada.Value = Math.Clamp(prog, prgMetaSeleccionada.Minimum, prgMetaSeleccionada.Maximum);

                var (sem, fechaEst) = _calculadora.ProyectarMeta(acum, primera.MontoObjetivo, primera.AporteSemanalComprometido, bill?.TnaPorcentaje ?? 0m);
                lblDetalleMeta.Text = sem >= 0
                    ? $"{primera.Nombre}: ${acum:N2} / ${primera.MontoObjetivo:N2} | Faltan {sem} semanas (~{fechaEst:dd/MM/yyyy})"
                    : $"{primera.Nombre}: ${acum:N2} / ${primera.MontoObjetivo:N2} | Configurá aporte semanal o TNA";
            }
            else
            {
                prgMetaSeleccionada.Value = 0;
                lblDetalleMeta.Text = "Aún no creaste metas de ahorro.";
            }
        }

        private static int metaPorcentajeInt(decimal actual, decimal objetivo)
        {
            if (objetivo <= 0) return 100;
            return (int)Math.Round(Math.Clamp((actual / objetivo) * 100m, 0m, 100m));
        }
    }
}