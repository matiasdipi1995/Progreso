using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Desktop.Services;

namespace Progreso.Desktop
{
    public partial class UcProductividad : UserControl
    {
        private LocalDatabaseService? _dbService;
        private SesionLocalService? _sesionService;

        private RepositorioSincronizable<TareaTemporal>? _repoTareas;
        private RepositorioSincronizable<PasoTarea>? _repoPasos;
        private RepositorioSincronizable<RutinaFija>? _repoRutinas;
        private RepositorioSincronizable<RegistroRutinaDiaria>? _repoRegistrosRutina;

        private List<TareaTemporal> _tareas = new();
        private List<PasoTarea> _pasos = new();
        private List<RutinaFija> _rutinas = new();
        private List<RegistroRutinaDiaria> _registrosRutina = new();

        public UcProductividad()
        {
            InitializeComponent();
            ConfigurarControlesIniciales();
        }

        public async Task InicializarAsync(LocalDatabaseService dbService, SesionLocalService sesionService)
        {
            _dbService = dbService;
            _sesionService = sesionService;

            _repoTareas = new RepositorioSincronizable<TareaTemporal>(_dbService);
            _repoPasos = new RepositorioSincronizable<PasoTarea>(_dbService);
            _repoRutinas = new RepositorioSincronizable<RutinaFija>(_dbService);
            _repoRegistrosRutina = new RepositorioSincronizable<RegistroRutinaDiaria>(_dbService);

            await RefrescarTodoAsync();
        }

        private T? BuscarControl<T>(string nombre) where T : Control
        {
            return Controls.Find(nombre, searchAllChildren: true).OfType<T>().FirstOrDefault();
        }

        private void ConfigurarControlesIniciales()
        {
            ConfigurarDiasSemana();

            ConfigurarGrilla(BuscarControl<DataGridView>("dgvHoy"));
            ConfigurarGrilla(BuscarControl<DataGridView>("dgvPasos"));
            ConfigurarGrilla(BuscarControl<DataGridView>("dgvRutinas"));

            var numOrden = BuscarControl<NumericUpDown>("numOrdenPaso");
            if (numOrden is not null)
            {
                numOrden.Minimum = 1;
                numOrden.Maximum = 500;
            }

            var cmbTareas = BuscarControl<ComboBox>("cmbTareas");
            if (cmbTareas is not null)
            {
                cmbTareas.SelectedIndexChanged -= cmbTareas_SelectedIndexChanged;
                cmbTareas.SelectedIndexChanged += cmbTareas_SelectedIndexChanged;
            }

            ConectarClick("btnEditarTarea", btnEditarTarea_Click);
            ConectarClick("btnEliminarTarea", btnEliminarTarea_Click);
            ConectarClick("btnMarcarPaso", btnMarcarPaso_Click);
            ConectarClick("btnEditarPaso", btnEditarPaso_Click);
            ConectarClick("btnEliminarPaso", btnEliminarPaso_Click);
            ConectarClick("btnEditarRutina", btnEditarRutina_Click);
            ConectarClick("btnEliminarRutina", btnEliminarRutina_Click);
        }

        private void ConectarClick(string nombreBoton, EventHandler handler)
        {
            var btn = BuscarControl<Button>(nombreBoton);
            if (btn is null) return;
            btn.Click -= handler;
            btn.Click += handler;
        }

        private static void ConfigurarGrilla(DataGridView? dgv)
        {
            if (dgv is null) return;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
        }

        private void ConfigurarDiasSemana()
        {
            var clb = BuscarControl<CheckedListBox>("clbDiasSemana");
            if (clb is null || clb.Items.Count > 0) return;

            clb.Items.Add("Domingo", false);   // 0
            clb.Items.Add("Lunes", true);      // 1
            clb.Items.Add("Martes", true);     // 2
            clb.Items.Add("Miércoles", true);  // 3
            clb.Items.Add("Jueves", true);     // 4
            clb.Items.Add("Viernes", true);    // 5
            clb.Items.Add("Sábado", false);    // 6
        }

        public async Task RefrescarTodoAsync()
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoTareas is null || _repoPasos is null
                || _repoRutinas is null || _repoRegistrosRutina is null)
                return;

            Guid usuarioId = sesion.UsuarioId;
            Guid? tareaSeleccionadaId = (BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal)?.Id;

            _tareas = await _repoTareas.ObtenerActivosAsync(usuarioId);
            _pasos = await _repoPasos.ObtenerActivosAsync(usuarioId);
            _rutinas = await _repoRutinas.ObtenerActivosAsync(usuarioId);
            _registrosRutina = await _repoRegistrosRutina.ObtenerActivosAsync(usuarioId);

            var cmbTareas = BuscarControl<ComboBox>("cmbTareas");
            if (cmbTareas is not null)
            {
                cmbTareas.DataSource = null;
                cmbTareas.DisplayMember = nameof(TareaTemporal.Titulo);
                cmbTareas.ValueMember = nameof(TareaTemporal.Id);
                cmbTareas.DataSource = _tareas;

                if (tareaSeleccionadaId.HasValue)
                {
                    var previa = _tareas.FirstOrDefault(t => t.Id == tareaSeleccionadaId.Value);
                    if (previa is not null)
                        cmbTareas.SelectedItem = previa;
                }
            }

            ActualizarVistaHoy();
            ActualizarGrillaPasos();
            ActualizarGrillaRutinas();
            SugerirSiguienteOrdenPaso();
        }

        private void cmbTareas_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarGrillaPasos();
            SugerirSiguienteOrdenPaso();
        }

        private void SugerirSiguienteOrdenPaso()
        {
            var numOrden = BuscarControl<NumericUpDown>("numOrdenPaso");
            var tarea = BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal;
            if (numOrden is null) return;

            int siguiente = 1;
            if (tarea is not null)
            {
                var pasosTarea = _pasos.Where(p => p.TareaTemporalId == tarea.Id).ToList();
                if (pasosTarea.Count > 0)
                    siguiente = pasosTarea.Max(p => p.Orden) + 1;
            }

            numOrden.Value = Math.Clamp(siguiente, (int)numOrden.Minimum, (int)numOrden.Maximum);
        }

        // ==================== TAREAS ====================

        private async void btnCrearTarea_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoTareas is null) return;

            string titulo = BuscarControl<TextBox>("txtTituloTarea")?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("Ingresá un título para la tarea temporal.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tarea = new TareaTemporal
            {
                Titulo = titulo,
                Completada = false
            };

            await _repoTareas.GuardarAsync(tarea, sesion.UsuarioId);

            var txtTitulo = BuscarControl<TextBox>("txtTituloTarea");
            if (txtTitulo is not null) txtTitulo.Clear();

            await RefrescarTodoAsync();
            var cmbTareas = BuscarControl<ComboBox>("cmbTareas");
            if (cmbTareas is not null)
                cmbTareas.SelectedItem = _tareas.FirstOrDefault(t => t.Id == tarea.Id);
        }

        private async void btnEditarTarea_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var tarea = BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal;
            var txtTitulo = BuscarControl<TextBox>("txtTituloTarea");
            if (sesion is null || _repoTareas is null || txtTitulo is null) return;

            if (tarea is null)
            {
                MessageBox.Show("Seleccioná una tarea en el desplegable para editar.", "Tarea requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nuevoTitulo = txtTitulo.Text.Trim();
            if (string.IsNullOrWhiteSpace(nuevoTitulo))
            {
                txtTitulo.Text = tarea.Titulo;
                txtTitulo.Focus();
                MessageBox.Show("Se cargó el título actual. Modificalo y volvé a tocar 'Editar Tarea'.",
                    "Modo edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            tarea.Titulo = nuevoTitulo;
            await _repoTareas.GuardarAsync(tarea, sesion.UsuarioId);
            txtTitulo.Clear();
            await RefrescarTodoAsync();
        }

        private async void btnEliminarTarea_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var tarea = BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal;
            if (sesion is null || _repoTareas is null || _repoPasos is null || tarea is null) return;

            var confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar la tarea '{tarea.Titulo}' y todos sus pasos?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            foreach (var paso in _pasos.Where(p => p.TareaTemporalId == tarea.Id).ToList())
                await _repoPasos.EliminarLogicoAsync(paso.Id, sesion.UsuarioId);

            await _repoTareas.EliminarLogicoAsync(tarea.Id, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        // ==================== PASOS ====================

        private PasoTarea? ObtenerPasoSeleccionado()
        {
            var dgvPasos = BuscarControl<DataGridView>("dgvPasos");
            if (dgvPasos?.CurrentRow?.Cells["Id"]?.Value is Guid id)
                return _pasos.FirstOrDefault(p => p.Id == id);
            return null;
        }

        private async void btnAgregarPaso_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoPasos is null) return;

            var tarea = BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal;
            if (tarea is null)
            {
                MessageBox.Show("Primero creá o seleccioná una tarea temporal.", "Tarea requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string descripcion = BuscarControl<TextBox>("txtDescripcionPaso")?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                MessageBox.Show("Ingresá la descripción del paso.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orden = (int)(BuscarControl<NumericUpDown>("numOrdenPaso")?.Value ?? 1);
            DateTime fechaLocal = BuscarControl<DateTimePicker>("dtpFechaPaso")?.Value.Date ?? DateTime.Today;
            DateTime fechaUtc = DateTime.SpecifyKind(fechaLocal, DateTimeKind.Utc);

            var paso = new PasoTarea
            {
                TareaTemporalId = tarea.Id,
                Orden = Math.Max(1, orden),
                Descripcion = descripcion,
                FechaProgramadaUtc = fechaUtc,
                Completado = false
            };

            await _repoPasos.GuardarAsync(paso, sesion.UsuarioId);

            var txtDesc = BuscarControl<TextBox>("txtDescripcionPaso");
            if (txtDesc is not null) txtDesc.Clear();

            await RefrescarTodoAsync();
        }

        private async void btnMarcarPaso_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var paso = ObtenerPasoSeleccionado();
            if (sesion is null || _repoPasos is null || _repoTareas is null) return;

            if (paso is null)
            {
                MessageBox.Show("Seleccioná un paso de la tabla para marcarlo.", "Paso requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            paso.Completado = !paso.Completado;
            await _repoPasos.GuardarAsync(paso, sesion.UsuarioId);
            await ActualizarEstadoTareaPadreAsync(paso.TareaTemporalId, sesion.UsuarioId);

            await RefrescarTodoAsync();
        }

        private async void btnEditarPaso_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var paso = ObtenerPasoSeleccionado();
            var txtDesc = BuscarControl<TextBox>("txtDescripcionPaso");
            var numOrden = BuscarControl<NumericUpDown>("numOrdenPaso");
            var dtpFecha = BuscarControl<DateTimePicker>("dtpFechaPaso");

            if (sesion is null || _repoPasos is null || txtDesc is null) return;

            if (paso is null)
            {
                MessageBox.Show("Seleccioná un paso de la tabla para editar.", "Paso requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nuevaDesc = txtDesc.Text.Trim();
            if (string.IsNullOrWhiteSpace(nuevaDesc))
            {
                txtDesc.Text = paso.Descripcion;
                if (numOrden is not null)
                    numOrden.Value = Math.Clamp(paso.Orden, (int)numOrden.Minimum, (int)numOrden.Maximum);
                if (dtpFecha is not null)
                    dtpFecha.Value = paso.FechaProgramadaUtc.Date;

                txtDesc.Focus();
                MessageBox.Show("Se cargaron los datos del paso. Modificalos y volvé a tocar 'Editar Paso'.",
                    "Modo edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            paso.Descripcion = nuevaDesc;
            if (numOrden is not null) paso.Orden = Math.Max(1, (int)numOrden.Value);
            if (dtpFecha is not null) paso.FechaProgramadaUtc = DateTime.SpecifyKind(dtpFecha.Value.Date, DateTimeKind.Utc);

            await _repoPasos.GuardarAsync(paso, sesion.UsuarioId);
            txtDesc.Clear();
            await RefrescarTodoAsync();
        }

        private async void btnEliminarPaso_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var paso = ObtenerPasoSeleccionado();
            if (sesion is null || _repoPasos is null || paso is null) return;

            var confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar el paso '#{paso.Orden} - {paso.Descripcion}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            await _repoPasos.EliminarLogicoAsync(paso.Id, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        private async Task ActualizarEstadoTareaPadreAsync(Guid tareaId, Guid usuarioId)
        {
            if (_repoTareas is null) return;
            var pasosDeTarea = _pasos.Where(p => p.TareaTemporalId == tareaId).ToList();
            var tareaPadre = _tareas.FirstOrDefault(t => t.Id == tareaId);
            if (tareaPadre is null || pasosDeTarea.Count == 0) return;

            tareaPadre.Completada = pasosDeTarea.All(p => p.Completado);
            await _repoTareas.GuardarAsync(tareaPadre, usuarioId);
        }

        // ==================== RUTINAS ====================

        private RutinaFija? ObtenerRutinaSeleccionada()
        {
            var dgvRutinas = BuscarControl<DataGridView>("dgvRutinas");
            if (dgvRutinas?.CurrentRow?.Cells["Id"]?.Value is Guid id)
                return _rutinas.FirstOrDefault(r => r.Id == id);
            return null;
        }

        private List<int> ObtenerDiasSeleccionados()
        {
            var clb = BuscarControl<CheckedListBox>("clbDiasSemana");
            var diasIndices = new List<int>();
            if (clb is null) return diasIndices;

            for (int i = 0; i < clb.Items.Count; i++)
            {
                if (clb.GetItemChecked(i))
                    diasIndices.Add(i);
            }
            return diasIndices;
        }

        private async void btnCrearRutina_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoRutinas is null) return;

            string titulo = BuscarControl<TextBox>("txtTituloRutina")?.Text.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("Ingresá un título para la rutina fija.", "Dato requerido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var diasIndices = ObtenerDiasSeleccionados();
            if (diasIndices.Count == 0)
            {
                MessageBox.Show("Seleccioná al menos un día de la semana.", "Días requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rutina = new RutinaFija
            {
                Titulo = titulo,
                DiasSemanaCsv = string.Join(",", diasIndices)
            };

            await _repoRutinas.GuardarAsync(rutina, sesion.UsuarioId);

            var txtRutina = BuscarControl<TextBox>("txtTituloRutina");
            if (txtRutina is not null) txtRutina.Clear();

            await RefrescarTodoAsync();
        }

        private async void btnEditarRutina_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var rutina = ObtenerRutinaSeleccionada();
            var txtRutina = BuscarControl<TextBox>("txtTituloRutina");
            var clb = BuscarControl<CheckedListBox>("clbDiasSemana");
            if (sesion is null || _repoRutinas is null || txtRutina is null) return;

            if (rutina is null)
            {
                MessageBox.Show("Seleccioná una rutina de la tabla para editar.", "Rutina requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nuevoTitulo = txtRutina.Text.Trim();
            if (string.IsNullOrWhiteSpace(nuevoTitulo))
            {
                txtRutina.Text = rutina.Titulo;
                if (clb is not null)
                {
                    var diasActuales = rutina.DiasSemanaCsv
                        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .ToHashSet();

                    for (int i = 0; i < clb.Items.Count; i++)
                        clb.SetItemChecked(i, diasActuales.Contains(i.ToString()));
                }

                txtRutina.Focus();
                MessageBox.Show("Se cargaron los datos de la rutina. Modificalos y volvé a tocar 'Editar Rutina'.",
                    "Modo edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var diasIndices = ObtenerDiasSeleccionados();
            if (diasIndices.Count == 0)
            {
                MessageBox.Show("Seleccioná al menos un día de la semana.", "Días requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            rutina.Titulo = nuevoTitulo;
            rutina.DiasSemanaCsv = string.Join(",", diasIndices);

            await _repoRutinas.GuardarAsync(rutina, sesion.UsuarioId);
            txtRutina.Clear();
            await RefrescarTodoAsync();
        }

        private async void btnEliminarRutina_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var rutina = ObtenerRutinaSeleccionada();
            if (sesion is null || _repoRutinas is null || rutina is null) return;

            var confirmar = MessageBox.Show(
                $"¿Seguro que querés eliminar la rutina '{rutina.Titulo}'?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

            await _repoRutinas.EliminarLogicoAsync(rutina.Id, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        // ==================== HOY ====================

        private async void btnMarcarHoyCompletado_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            var dgvHoy = BuscarControl<DataGridView>("dgvHoy");
            if (sesion is null || dgvHoy?.CurrentRow?.DataBoundItem is null
                || _repoPasos is null || _repoTareas is null || _repoRegistrosRutina is null)
                return;

            string? tipoItem = dgvHoy.CurrentRow.Cells["Tipo"]?.Value?.ToString();
            string? idTexto = dgvHoy.CurrentRow.Cells["IdInterno"]?.Value?.ToString();
            if (!Guid.TryParse(idTexto, out Guid itemId)) return;

            if (tipoItem == "Paso")
            {
                var paso = _pasos.FirstOrDefault(p => p.Id == itemId);
                if (paso is null) return;

                paso.Completado = true;
                await _repoPasos.GuardarAsync(paso, sesion.UsuarioId);
                await ActualizarEstadoTareaPadreAsync(paso.TareaTemporalId, sesion.UsuarioId);
            }
            else if (tipoItem == "Rutina")
            {
                DateTime hoyUtc = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc);
                var registroExistente = _registrosRutina.FirstOrDefault(r =>
                    r.RutinaFijaId == itemId && r.FechaCumplimientoUtc.Date == DateTime.Today);

                if (registroExistente is null)
                {
                    var nuevoRegistro = new RegistroRutinaDiaria
                    {
                        RutinaFijaId = itemId,
                        FechaCumplimientoUtc = hoyUtc
                    };
                    await _repoRegistrosRutina.GuardarAsync(nuevoRegistro, sesion.UsuarioId);
                }
            }

            await RefrescarTodoAsync();
        }

        private void ActualizarVistaHoy()
        {
            var dgvHoy = BuscarControl<DataGridView>("dgvHoy");
            if (dgvHoy is null) return;

            DateTime hoyLocal = DateTime.Today;
            string diaHoyNumero = ((int)hoyLocal.DayOfWeek).ToString();

            var filasHoy = new List<object>();

            // 1. Pasos temporales programados para hoy (solo pendientes)
            var pasosHoy = _pasos
                .Where(p => p.FechaProgramadaUtc.Date == hoyLocal && !p.Completado)
                .OrderBy(p => p.Orden);

            foreach (var paso in pasosHoy)
            {
                string tituloTarea = _tareas.FirstOrDefault(t => t.Id == paso.TareaTemporalId)?.Titulo ?? "Tarea";
                filasHoy.Add(new
                {
                    IdInterno = paso.Id.ToString(),
                    Tipo = "Paso",
                    Estado = "Pendiente",
                    Actividad = $"[{tituloTarea}] #{paso.Orden} - {paso.Descripcion}"
                });
            }

            // 2. Rutinas fijas de hoy que todavía no fueron cumplidas
            var rutinasHoy = _rutinas.Where(r =>
                r.DiasSemanaCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Contains(diaHoyNumero));

            foreach (var rutina in rutinasHoy)
            {
                bool cumplidaHoy = _registrosRutina.Any(reg =>
                    reg.RutinaFijaId == rutina.Id && reg.FechaCumplimientoUtc.Date == hoyLocal);

                if (cumplidaHoy) continue;

                filasHoy.Add(new
                {
                    IdInterno = rutina.Id.ToString(),
                    Tipo = "Rutina",
                    Estado = "Pendiente",
                    Actividad = rutina.Titulo
                });
            }

            dgvHoy.DataSource = filasHoy;
            if (dgvHoy.Columns["IdInterno"] is not null)
                dgvHoy.Columns["IdInterno"]!.Visible = false;
        }

        private void ActualizarGrillaPasos()
        {
            var dgvPasos = BuscarControl<DataGridView>("dgvPasos");
            if (dgvPasos is null) return;

            var tareaSeleccionada = BuscarControl<ComboBox>("cmbTareas")?.SelectedItem as TareaTemporal;
            var filtrados = tareaSeleccionada is null
                ? _pasos
                : _pasos.Where(p => p.TareaTemporalId == tareaSeleccionada.Id);

            dgvPasos.DataSource = filtrados
                .OrderBy(p => p.Orden)
                .Select(p => new
                {
                    p.Id,
                    Paso = p.Orden,
                    p.Descripcion,
                    Fecha = p.FechaProgramadaUtc.ToString("dd/MM/yyyy"),
                    Estado = p.Completado ? "Hecho" : "Pendiente"
                }).ToList();

            if (dgvPasos.Columns["Id"] is not null)
                dgvPasos.Columns["Id"]!.Visible = false;
        }

        private void ActualizarGrillaRutinas()
        {
            var dgvRutinas = BuscarControl<DataGridView>("dgvRutinas");
            if (dgvRutinas is null) return;

            dgvRutinas.DataSource = _rutinas.Select(r => new
            {
                r.Id,
                r.Titulo,
                Dias = FormatearDiasCsv(r.DiasSemanaCsv)
            }).ToList();

            if (dgvRutinas.Columns["Id"] is not null)
                dgvRutinas.Columns["Id"]!.Visible = false;
        }

        private static string FormatearDiasCsv(string csv)
        {
            string[] nombres = { "Dom", "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb" };
            var partes = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out int d) && d is >= 0 and <= 6 ? nombres[d] : s);
            return string.Join(", ", partes);
        }
    }
}