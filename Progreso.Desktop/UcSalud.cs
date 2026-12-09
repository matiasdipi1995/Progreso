using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Core.Services;
using Progreso.Desktop.Services;

namespace Progreso.Desktop
{
    public partial class UcSalud : UserControl
    {
        private readonly CalculadoraSaludService _calculadoraSalud = new();
        private LocalDatabaseService? _dbService;
        private SesionLocalService? _sesionService;

        private RepositorioSincronizable<PerfilSalud>? _repoPerfiles;
        private RepositorioSincronizable<RegistroPeso>? _repoPesos;
        private RepositorioSincronizable<RegistroHabitoTiempo>? _repoTiempo;
        private RepositorioSincronizable<LibroLectura>? _repoLibros;

        private PerfilSalud? _perfilActual;
        private List<RegistroPeso> _registrosPeso = new();
        private List<RegistroHabitoTiempo> _registrosTiempo = new();
        private List<LibroLectura> _libros = new();

        public UcSalud()
        {
            InitializeComponent();
            var pnlGrafico = BuscarControl<Panel>("pnlGraficoTiempo");
            if (pnlGrafico is not null)
                pnlGrafico.Paint += PnlGraficoTiempo_Paint;
        }

        public async Task InicializarAsync(LocalDatabaseService dbService, SesionLocalService sesionService)
        {
            _dbService = dbService;
            _sesionService = sesionService;

            _repoPerfiles = new RepositorioSincronizable<PerfilSalud>(_dbService);
            _repoPesos = new RepositorioSincronizable<RegistroPeso>(_dbService);
            _repoTiempo = new RepositorioSincronizable<RegistroHabitoTiempo>(_dbService);
            _repoLibros = new RepositorioSincronizable<LibroLectura>(_dbService);

            await RefrescarTodoAsync();
        }

        private T? BuscarControl<T>(string nombre) where T : Control
        {
            return Controls.Find(nombre, searchAllChildren: true).OfType<T>().FirstOrDefault();
        }

        public async Task RefrescarTodoAsync()
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoPerfiles is null || _repoPesos is null
                || _repoTiempo is null || _repoLibros is null)
                return;

            Guid usuarioId = sesion.UsuarioId;

            var perfiles = await _repoPerfiles.ObtenerActivosAsync(usuarioId);
            _perfilActual = perfiles.OrderByDescending(p => p.UltimaModificacionUtc).FirstOrDefault();

            _registrosPeso = (await _repoPesos.ObtenerActivosAsync(usuarioId))
                .OrderByDescending(r => r.FechaRegistroUtc)
                .ToList();

            _registrosTiempo = (await _repoTiempo.ObtenerActivosAsync(usuarioId))
                .OrderByDescending(r => r.FechaRegistroUtc)
                .ToList();

            _libros = (await _repoLibros.ObtenerActivosAsync(usuarioId))
                .OrderBy(l => l.Titulo)
                .ToList();

            ActualizarVistaSalud();
            ActualizarVistaTiempo();
            ActualizarVistaLectura();
        }

        private async void btnGuardarPerfilSalud_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoPerfiles is null) return;

            double altura = (double)(BuscarControl<NumericUpDown>("numAlturaCm")?.Value ?? 0);
            double pesoInicial = (double)(BuscarControl<NumericUpDown>("numPesoInicial")?.Value ?? 0);
            double pesoObjetivo = (double)(BuscarControl<NumericUpDown>("numPesoObjetivo")?.Value ?? 0);

            if (altura <= 0 || pesoInicial <= 0)
            {
                MessageBox.Show("Ingresá una altura y un peso inicial válidos.", "Datos requeridos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _perfilActual ??= new PerfilSalud();
            _perfilActual.AlturaCm = altura;
            _perfilActual.PesoInicialKg = pesoInicial;
            _perfilActual.PesoObjetivoKg = pesoObjetivo;

            await _repoPerfiles.GuardarAsync(_perfilActual, sesion.UsuarioId);

            if (_registrosPeso.Count == 0 && _repoPesos is not null)
            {
                await _repoPesos.GuardarAsync(new RegistroPeso
                {
                    PesoKg = pesoInicial,
                    FechaRegistroUtc = DateTime.UtcNow
                }, sesion.UsuarioId);
            }

            await RefrescarTodoAsync();
        }

        private async void btnRegistrarPeso_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoPesos is null) return;

            double pesoNuevo = (double)(BuscarControl<NumericUpDown>("numPesoActual")?.Value ?? 0);
            if (pesoNuevo <= 0)
            {
                MessageBox.Show("Ingresá un peso actual mayor a cero.", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var registro = new RegistroPeso
            {
                PesoKg = pesoNuevo,
                FechaRegistroUtc = DateTime.UtcNow
            };

            await _repoPesos.GuardarAsync(registro, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        private void ActualizarVistaSalud()
        {
            var lblImc = BuscarControl<Label>("lblImcResultado");
            var prgPeso = BuscarControl<ProgressBar>("prgPesoInvertido");
            var dgvPesos = BuscarControl<DataGridView>("dgvPesos");

            if (_perfilActual is not null)
            {
                var numAlt = BuscarControl<NumericUpDown>("numAlturaCm");
                var numIni = BuscarControl<NumericUpDown>("numPesoInicial");
                var numObj = BuscarControl<NumericUpDown>("numPesoObjetivo");

                if (numAlt is not null && _perfilActual.AlturaCm > 0)
                    numAlt.Value = Math.Clamp((decimal)_perfilActual.AlturaCm, numAlt.Minimum, numAlt.Maximum);
                if (numIni is not null && _perfilActual.PesoInicialKg > 0)
                    numIni.Value = Math.Clamp((decimal)_perfilActual.PesoInicialKg, numIni.Minimum, numIni.Maximum);
                if (numObj is not null && _perfilActual.PesoObjetivoKg > 0)
                    numObj.Value = Math.Clamp((decimal)_perfilActual.PesoObjetivoKg, numObj.Minimum, numObj.Maximum);
            }

            double pesoActual = _registrosPeso.FirstOrDefault()?.PesoKg ?? _perfilActual?.PesoInicialKg ?? 0;

            if (_perfilActual is not null && _perfilActual.AlturaCm > 0 && pesoActual > 0)
            {
                var res = _calculadoraSalud.CalcularProgresoPeso(
                    _perfilActual.AlturaCm,
                    _perfilActual.PesoInicialKg > 0 ? _perfilActual.PesoInicialKg : pesoActual,
                    pesoActual,
                    _perfilActual.PesoObjetivoKg);

                string estadoSemaforo = res.Semaforo switch
                {
                    EstadoSemaforoImc.Normal => "VERDE (Peso normal)",
                    EstadoSemaforoImc.BajoPeso => "AMARILLO (Bajo peso)",
                    EstadoSemaforoImc.Sobrepeso => "NARANJA (Sobrepeso)",
                    _ => "ROJO (Obesidad)"
                };

                if (lblImc is not null)
                {
                    lblImc.Text =
                        $"IMC: {res.Imc:N1} - {estadoSemaforo} | " +
                        $"Faltan: {res.KilosHastaPesoIdeal:N1} kg | " +
                        $"Avance: {res.PorcentajeProgresoInvertido:N1}%";

                    lblImc.ForeColor = res.Semaforo switch
                    {
                        EstadoSemaforoImc.Normal => Color.DarkGreen,
                        EstadoSemaforoImc.BajoPeso => Color.DarkGoldenrod,
                        EstadoSemaforoImc.Sobrepeso => Color.DarkOrange,
                        _ => Color.Crimson
                    };
                }

                if (prgPeso is not null)
                {
                    int val = (int)Math.Round(res.PorcentajeProgresoInvertido);
                    prgPeso.Value = Math.Clamp(val, prgPeso.Minimum, prgPeso.Maximum);
                }
            }
            else if (lblImc is not null)
            {
                lblImc.Text = "Configurá altura y peso para calcular tu IMC.";
                lblImc.ForeColor = SystemColors.ControlText;
                if (prgPeso is not null) prgPeso.Value = 0;
            }

            if (dgvPesos is not null)
            {
                dgvPesos.DataSource = _registrosPeso.Select(p => new
                {
                    Fecha = p.FechaRegistroUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                    PesoKg = $"{p.PesoKg:N1} kg"
                }).ToList();
            }
        }

        private async void btnRegistrarTiempo_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoTiempo is null) return;

            int minutos = (int)(BuscarControl<NumericUpDown>("numMinutosHabito")?.Value ?? 0);
            if (minutos <= 0)
            {
                MessageBox.Show("Ingresá una cantidad de minutos mayor a cero.", "Minutos inválidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nombreHabito = BuscarControl<TextBox>("txtNombreHabito")?.Text.Trim() ?? string.Empty;
            string notas = BuscarControl<TextBox>("txtNotasHabito")?.Text.Trim() ?? string.Empty;

            var reg = new RegistroHabitoTiempo
            {
                NombreHabito = string.IsNullOrWhiteSpace(nombreHabito) ? "Meditación" : nombreHabito,
                Minutos = minutos,
                Notas = notas,
                FechaRegistroUtc = DateTime.UtcNow
            };

            await _repoTiempo.GuardarAsync(reg, sesion.UsuarioId);

            var txtNotas = BuscarControl<TextBox>("txtNotasHabito");
            if (txtNotas is not null) txtNotas.Clear();

            await RefrescarTodoAsync();
        }

        private void ActualizarVistaTiempo()
        {
            var lblTiempo = BuscarControl<Label>("lblResumenTiempo");
            var dgvTiempo = BuscarControl<DataGridView>("dgvTiempo");
            var pnlGrafico = BuscarControl<Panel>("pnlGraficoTiempo");

            int totalMinutos = _registrosTiempo.Sum(r => r.Minutos);
            int recordSesion = _registrosTiempo.Count > 0 ? _registrosTiempo.Max(r => r.Minutos) : 0;

            if (lblTiempo is not null)
                lblTiempo.Text = $"Acumulado total: {totalMinutos} min | Récord en una sesión: {recordSesion} min";

            if (dgvTiempo is not null)
            {
                dgvTiempo.DataSource = _registrosTiempo.Select(r => new
                {
                    Fecha = r.FechaRegistroUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                    Hábito = r.NombreHabito,
                    r.Minutos,
                    r.Notas
                }).ToList();
            }

            pnlGrafico?.Invalidate();
        }

        private void PnlGraficoTiempo_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel panel) return;

            var ultimos7Dias = Enumerable.Range(0, 7)
                .Select(offset => DateTime.Today.AddDays(-6 + offset))
                .ToList();

            var valoresPorDia = ultimos7Dias.Select(dia => new
            {
                Etiqueta = dia.ToString("ddd"),
                Minutos = _registrosTiempo
                    .Where(r => r.FechaRegistroUtc.ToLocalTime().Date == dia)
                    .Sum(r => r.Minutos)
            }).ToList();

            int maxMin = Math.Max(10, valoresPorDia.Max(v => v.Minutos));
            int margenIzq = 12;
            int margenSup = 12;
            int margenInf = 24;
            int altoDisponible = Math.Max(20, panel.Height - margenSup - margenInf);
            int anchoCol = Math.Max(24, (panel.Width - margenIzq * 2) / 7);

            using var brushBarra = new SolidBrush(Color.SteelBlue);
            using var brushTexto = new SolidBrush(panel.ForeColor);
            using var font = new Font(Font.FontFamily, 8f);

            for (int i = 0; i < valoresPorDia.Count; i++)
            {
                var item = valoresPorDia[i];
                int altoBarra = (int)Math.Round((item.Minutos / (double)maxMin) * altoDisponible);
                int x = margenIzq + i * anchoCol + 4;
                int y = margenSup + (altoDisponible - altoBarra);
                int w = Math.Max(12, anchoCol - 10);

                if (altoBarra > 0)
                    e.Graphics.FillRectangle(brushBarra, x, y, w, altoBarra);

                e.Graphics.DrawString($"{item.Etiqueta} ({item.Minutos}m)", font, brushTexto, x - 2, panel.Height - 18);
            }
        }

        private async void btnCrearLibro_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoLibros is null) return;

            string titulo = BuscarControl<TextBox>("txtTituloLibro")?.Text.Trim() ?? string.Empty;
            int totalPaginas = (int)(BuscarControl<NumericUpDown>("numTotalPaginas")?.Value ?? 0);

            if (string.IsNullOrWhiteSpace(titulo) || totalPaginas <= 0)
            {
                MessageBox.Show("Ingresá un título y un total de páginas mayor a cero.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var libro = new LibroLectura
            {
                Titulo = titulo,
                TotalPaginas = totalPaginas,
                PaginasLeidas = 0
            };

            await _repoLibros.GuardarAsync(libro, sesion.UsuarioId);

            var txtTitulo = BuscarControl<TextBox>("txtTituloLibro");
            if (txtTitulo is not null) txtTitulo.Clear();

            await RefrescarTodoAsync();
        }

        private async void btnSumarTresPaginas_Click(object? sender, EventArgs e)
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null || _repoLibros is null || _libros.Count == 0) return;

            var dgvLibros = BuscarControl<DataGridView>("dgvLibros");
            string? tituloSeleccionado = dgvLibros?.CurrentRow?.Cells["Titulo"]?.Value?.ToString();

            var libro = _libros.FirstOrDefault(l => l.Titulo == tituloSeleccionado) ?? _libros.First();
            libro.PaginasLeidas = Math.Min(libro.TotalPaginas, libro.PaginasLeidas + 3);

            await _repoLibros.GuardarAsync(libro, sesion.UsuarioId);
            await RefrescarTodoAsync();
        }

        private void ActualizarVistaLectura()
        {
            var dgvLibros = BuscarControl<DataGridView>("dgvLibros");
            var prgLectura = BuscarControl<ProgressBar>("prgLectura");
            var lblProgreso = BuscarControl<Label>("lblProgresoLectura");

            if (dgvLibros is not null)
            {
                dgvLibros.DataSource = _libros.Select(l => new
                {
                    l.Titulo,
                    Leidas = l.PaginasLeidas,
                    Total = l.TotalPaginas,
                    Restantes = Math.Max(0, l.TotalPaginas - l.PaginasLeidas)
                }).ToList();
            }

            var libroActual = _libros.FirstOrDefault();
            if (libroActual is not null && libroActual.TotalPaginas > 0)
            {
                int restantes = Math.Max(0, libroActual.TotalPaginas - libroActual.PaginasLeidas);
                int pct = (int)Math.Round(Math.Clamp((libroActual.PaginasLeidas / (double)libroActual.TotalPaginas) * 100.0, 0.0, 100.0));

                if (prgLectura is not null)
                    prgLectura.Value = Math.Clamp(pct, prgLectura.Minimum, prgLectura.Maximum);

                if (lblProgreso is not null)
                    lblProgreso.Text = $"Te faltan {restantes} páginas ({libroActual.PaginasLeidas}/{libroActual.TotalPaginas})";
            }
            else
            {
                if (prgLectura is not null) prgLectura.Value = 0;
                if (lblProgreso is not null) lblProgreso.Text = "Aún no agregaste libros para leer.";
            }
        }
    }
}