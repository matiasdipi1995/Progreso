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

        private record DiaSemanaItem(DayOfWeek Valor, string Nombre);

        public UcFinanzas()
        {
            InitializeComponent();
            ConfigurarControlesIniciales();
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

        private void ConfigurarControlesIniciales()
        {
            cmbTipoMovimiento.DataSource = Enum.GetValues(typeof(TipoMovimiento));

            var diasEnEspanol = new List<DiaSemanaItem>
            {
                new(DayOfWeek.Monday, "Lunes"),
                new(DayOfWeek.Tuesday, "Martes"),
                new(DayOfWeek.Wednesday, "Miércoles"),
                new(DayOfWeek.Thursday, "Jueves"),
                new(DayOfWeek.Friday, "Viernes"),
                new(DayOfWeek.Saturday, "Sábado"),
                new(DayOfWeek.Sunday, "Domingo")
            };

            cmbDiaRecordatorio.DisplayMember = nameof(DiaSemanaItem.Nombre);
            cmbDiaRecordatorio.ValueMember = nameof(DiaSemanaItem.Valor);
            cmbDiaRecordatorio.DataSource = diasEnEspanol;

            numMontoMovimiento.Maximum = 100000000;
            numMontoObjetivo.Maximum = 100000000;
            NumAporteSemanalControl.Maximum = 100000000;
            NumTnaControl.Maximum = 500;

            ConfigurarGrilla(dgvBilleteras);
            ConfigurarGrilla(dgvMovimientos);
            ConfigurarGrilla(dgvMetas);

            btnVerBilletera.Click -= btnVerBilletera_Click;
            btnVerBilletera.Click += btnVerBilletera_Click;

            btnEliminarBilletera.Click -= btnEliminarBilletera_Click;
            btnEliminarBilletera.Click += btnEliminarBilletera_Click;

            btnEliminarMeta.Click -= btnEliminarMeta_Click;
            btnEliminarMeta.Click += btnEliminarMeta_Click;
        }

        private static void ConfigurarGrilla(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }

        public async Task RefrescarTodoAsync()
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoBilleteras is null || _repoMovimientos is null || _repoMetas is null)
                return;

            Guid usuarioId = sesion.UsuarioId;
            Guid? billeteraSeleccionadaId = ObtenerBilleteraActual()?.Id;

            _billeteras = await _repoBilleteras.ObtenerActivosAsync(usuarioId);
            _movimientos = await _repoMovimientos.ObtenerActivosAsync(usuarioId);
            _metas = await _repoMetas.ObtenerActivosAsync(usuarioId);

            ActualizarGrillaBilleteras(billeteraSeleccionadaId);
            ActualizarVistaMovimientos();
            ActualizarVistaMetas();
        }

        private void ActualizarGrillaBilleteras(Guid? billeteraSeleccionadaId)
        {
            var filas = _billeteras.Select(b =>
            {
                var movs = _movimientos.Where(m => m.BilleteraId == b.Id).ToList();
                var resumen = _calculadora.CalcularEstadoBilletera(b, movs, DateTime.UtcNow);

                return new
                {
                    b.Id,
                    b.Nombre,
                    TNA = $"{b.TnaPorcentaje:N1}%",
                    Capital = $"${resumen.SaldoCapital:N2}",
                    Total = $"${resumen.SaldoTotal:N2}"
                };
            }).ToList();

            dgvBilleteras.DataSource = filas;

            if (dgvBilleteras.Columns["Id"] is not null)
                dgvBilleteras.Columns["Id"].Visible = false;

            if (billeteraSeleccionadaId.HasValue)
            {
                foreach (DataGridViewRow fila in dgvBilleteras.Rows)
                {
                    if (fila.Cells["Id"]?.Value is Guid id && id == billeteraSeleccionadaId.Value)
                    {
                        fila.Selected = true;
                        dgvBilleteras.CurrentCell = fila.Cells["Nombre"];
                        break;
                    }
                }
            }
        }

        private Billetera? ObtenerBilleteraActual()
        {
            if (dgvBilleteras.CurrentRow?.Cells["Id"]?.Value is Guid id)
                return _billeteras.FirstOrDefault(b => b.Id == id);

            return null;
        }

        private void btnVerBilletera_Click(object? sender, EventArgs e)
        {
            var billetera = ObtenerBilleteraActual();
            if (billetera is null)
            {
                MessageBox.Show("Seleccioná una billetera de la tabla primero.", "Billetera requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtNombreBilletera.Text = billetera.Nombre;
            var numTnaCtrl = NumTnaControl;
            numTnaCtrl.Value = Math.Clamp(billetera.TnaPorcentaje, numTnaCtrl.Minimum, numTnaCtrl.Maximum);

            ActualizarVistaMovimientos();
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
            txtNombreBilletera.Clear();
            NumTnaControl.Value = 0;

            await RefrescarTodoAsync();
        }

        private async void btnEliminarBilletera_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var billetera = ObtenerBilleteraActual();
            if (sesion is null || _repoBilleteras is null || billetera is null) return;

            var confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar la billetera '{billetera.Nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            await _repoBilleteras.EliminarLogicoAsync(billetera.Id, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        private async void btnAgregarMovimiento_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var billetera = ObtenerBilleteraActual();
            if (sesion is null || _repoMovimientos is null) return;

            if (billetera is null)
            {
                MessageBox.Show("Primero seleccioná una billetera en la tabla.", "Billetera requerida",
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

        private void ActualizarVistaMovimientos()
        {
            var billetera = ObtenerBilleteraActual();
            if (billetera is null)
            {
                dgvMovimientos.DataSource = null;
                return;
            }

            var movsBilletera = _movimientos
                .Where(m => m.BilleteraId == billetera.Id)
                .OrderByDescending(m => m.FechaMovimientoUtc)
                .ToList();

            dgvMovimientos.DataSource = movsBilletera.Select(m => new
            {
                Fecha = m.FechaMovimientoUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                Tipo = m.Tipo.ToString(),
                Monto = $"${m.Monto:N2}",
                Descripcion = m.Descripcion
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
                MessageBox.Show("Seleccioná una billetera asociada en la tabla de billeteras.", "Billetera requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var diaSeleccionado = cmbDiaRecordatorio.SelectedItem is DiaSemanaItem item
                ? item.Valor
                : DayOfWeek.Friday;

            var meta = new MetaAhorro
            {
                Nombre = nombreMeta,
                MontoObjetivo = numMontoObjetivo.Value,
                BilleteraAsociadaId = billetera.Id,
                AporteSemanalComprometido = NumAporteSemanalControl.Value,
                DiaRecordatorio = diaSeleccionado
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

            var meta = ObtenerMetaSeleccionada();
            if (meta is null)
            {
                MessageBox.Show("Seleccioná una meta de la tabla.", "Meta requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (meta.AporteSemanalComprometido <= 0)
            {
                MessageBox.Show("Esta meta no tiene configurado un aporte semanal mayor a cero.", "Sin aporte semanal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

        private async void btnEliminarMeta_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoMetas is null) return;

            var meta = ObtenerMetaSeleccionada();
            if (meta is null)
            {
                MessageBox.Show("Seleccioná una meta de la tabla para eliminar.", "Meta requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar la meta '{meta.Nombre}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            await _repoMetas.EliminarLogicoAsync(meta.Id, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        private MetaAhorro? ObtenerMetaSeleccionada()
        {
            if (dgvMetas.CurrentRow?.Cells["Meta"]?.Value is not string nombreSeleccionado)
                return _metas.FirstOrDefault();

            return _metas.FirstOrDefault(m => m.Nombre == nombreSeleccionado) ?? _metas.FirstOrDefault();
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
        }
    }
}