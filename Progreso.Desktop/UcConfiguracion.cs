using Progreso.Core.Data;
using Progreso.Core.Models;
using Progreso.Desktop.Services;

namespace Progreso.Desktop
{
    public partial class UcConfiguracion : UserControl
    {
        private LocalDatabaseService? _dbService;
        private SesionLocalService? _sesionService;
        private ApiClientService? _apiClient;

        public event Func<Task>? DatosActualizadosAsync;

        public UcConfiguracion()
        {
            InitializeComponent();
        }

        public void Inicializar(
            LocalDatabaseService dbService,
            SesionLocalService sesionService,
            ApiClientService apiClient)
        {
            _dbService = dbService;
            _sesionService = sesionService;
            _apiClient = apiClient;
            RefrescarEstadoSesion();
        }

        public void RefrescarEstadoSesion()
        {
            var sesion = _sesionService?.CargarSesion();
            if (sesion is null)
            {
                lblEstadoSync.Text = "Sin sesión activa";
                return;
            }

            string ultimaSync = sesion.UltimaSincronizacionUtc.HasValue
                ? sesion.UltimaSincronizacionUtc.Value.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss")
                : "Nunca";

            lblEstadoSync.Text = $"Usuario: {sesion.Email} | Última sync: {ultimaSync}";
        }

        private async void btnSincronizarAhora_Click(object sender, EventArgs e)
        {
            if (_dbService is null || _sesionService is null || _apiClient is null) return;

            var sesion = _sesionService.CargarSesion();
            if (sesion is null || string.IsNullOrWhiteSpace(sesion.TokenJwt))
            {
                MessageBox.Show("No hay token de sesión válido para sincronizar.", "Sesión requerida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSincronizarAhora.Enabled = false;
            lblEstadoSync.Text = "Sincronizando con la nube...";

            try
            {
                var resultado = await _apiClient.SincronizarAsync(_dbService, sesion.UsuarioId, sesion.TokenJwt);
                if (resultado.Exito)
                {
                    sesion.UltimaSincronizacionUtc = resultado.FechaSyncUtc ?? DateTime.UtcNow;
                    _sesionService.GuardarSesion(sesion);
                    RefrescarEstadoSesion();

                    if (DatosActualizadosAsync is not null)
                        await DatosActualizadosAsync.Invoke();

                    MessageBox.Show(resultado.Mensaje, "Sincronización exitosa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    RefrescarEstadoSesion();
                    MessageBox.Show(resultado.Mensaje, "Aviso de sincronización",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                btnSincronizarAhora.Enabled = true;
            }
        }

        private void btnCambiarPin_Click(object sender, EventArgs e)
        {
            if (_sesionService is null) return;

            using var formPin = new FormPin(_sesionService, modoCrearPin: true);
            if (formPin.ShowDialog() == DialogResult.OK && formPin.Autenticado)
            {
                MessageBox.Show("PIN de 4 dígitos actualizado.", "PIN guardado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnReiniciarApp_Click(object sender, EventArgs e)
        {
            if (_dbService is null || _sesionService is null) return;

            var sesion = _sesionService.CargarSesion();
            Guid usuarioId = sesion?.UsuarioId ?? Guid.Empty;

            var confirm1 = MessageBox.Show(
                "¿Seguro que querés borrar todos los datos locales de tu cuenta en este equipo?",
                "Confirmación 1 de 2 - Borrar datos",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm1 != DialogResult.Yes) return;

            var confirm2 = MessageBox.Show(
                "Esta acción eliminará billeteras, movimientos, metas, tareas, rutinas y registros de salud locales. ¿Confirmás reiniciar la app?",
                "Confirmación 2 de 2 - Acción irreversible",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation);

            if (confirm2 != DialogResult.Yes) return;

            if (usuarioId != Guid.Empty)
            {
                await new RepositorioSincronizable<Billetera>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<MovimientoBilletera>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<MetaAhorro>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<TareaTemporal>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<PasoTarea>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<RutinaFija>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<RegistroRutinaDiaria>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<PerfilSalud>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<RegistroPeso>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<RegistroHabitoTiempo>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
                await new RepositorioSincronizable<LibroLectura>(_dbService).BorrarTodoUsuarioAsync(usuarioId);
            }

            _sesionService.LimpiarSesion();
            MessageBox.Show("Datos locales eliminados. La aplicación se cerrará para reiniciar el flujo de acceso.",
                "Reinicio completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Application.Restart();
        }
    }
}