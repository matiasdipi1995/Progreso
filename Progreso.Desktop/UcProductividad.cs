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
            ConfigurarDiasSemana();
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
                cmbTareas.DisplayMember = nameof(TareaTemporal.Titulo);
                cmbTareas.ValueMember = nameof(TareaTemporal.Id);
                cmbTareas.DataSource = null;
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
        }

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

            var clb = BuscarControl<CheckedListBox>("clbDiasSemana");
            var diasIndices = new List<int>();
            if (clb is not null)
            {
                for (int i = 0; i < clb.Items.Count; i++)
                {
                    if (clb.GetItemChecked(i))
                        diasIndices.Add(i);
                }
            }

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

                paso.Completado = !paso.Completado;
                await _repoPasos.GuardarAsync(paso, sesion.UsuarioId);

                var pasosDeTarea = _pasos.Where(p => p.TareaTemporalId == paso.TareaTemporalId).ToList();
                var tareaPadre = _tareas.FirstOrDefault(t => t.Id == paso.TareaTemporalId);
                if (tareaPadre is not null && pasosDeTarea.Count > 0)
                {
                    bool todosListos = pasosDeTarea.All(p => p.Id == paso.Id ? paso.Completado : p.Completado);
                    tareaPadre.Completada = todosListos;
                    await _repoTareas.GuardarAsync(tareaPadre, sesion.UsuarioId);
                }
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
                else
                {
                    await _repoRegistrosRutina.EliminarLogicoAsync(registroExistente.Id, sesion.UsuarioId);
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

            // 1. Pasos temporales programados para hoy
            var pasosHoy = _pasos
                .Where(p => p.FechaProgramadaUtc.ToLocalTime().Date == hoyLocal)
                .OrderBy(p => p.Orden);

            foreach (var paso in pasosHoy)
            {
                string tituloTarea = _tareas.FirstOrDefault(t => t.Id == paso.TareaTemporalId)?.Titulo ?? "Tarea";
                filasHoy.Add(new
                {
                    IdInterno = paso.Id.ToString(),
                    Tipo = "Paso",
                    Estado = paso.Completado ? "Completado" : "Pendiente",
                    Actividad = $"[{tituloTarea}] #{paso.Orden} - {paso.Descripcion}"
                });
            }

            // 2. Rutinas fijas que aplican al día de hoy
            var rutinasHoy = _rutinas.Where(r =>
                r.DiasSemanaCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Contains(diaHoyNumero));

            foreach (var rutina in rutinasHoy)
            {
                bool cumplidaHoy = _registrosRutina.Any(reg =>
                    reg.RutinaFijaId == rutina.Id && reg.FechaCumplimientoUtc.ToLocalTime().Date == hoyLocal);

                filasHoy.Add(new
                {
                    IdInterno = rutina.Id.ToString(),
                    Tipo = "Rutina",
                    Estado = cumplidaHoy ? "Cumplida" : "Pendiente",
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
                    p.Orden,
                    p.Descripcion,
                    Fecha = p.FechaProgramadaUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                    Estado = p.Completado ? "Hecho" : "Pendiente"
                }).ToList();
        }

        private void ActualizarGrillaRutinas()
        {
            var dgvRutinas = BuscarControl<DataGridView>("dgvRutinas");
            if (dgvRutinas is null) return;

            dgvRutinas.DataSource = _rutinas.Select(r => new
            {
                r.Titulo,
                Dias = FormatearDiasCsv(r.DiasSemanaCsv)
            }).ToList();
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