using Progreso.Desktop.Services;

namespace Progreso.Desktop;

public partial class FormLogin : Form
{
    private readonly ApiClientService _apiClient;
    private readonly SesionLocalService _sesionService;

    public bool LoginExitoso { get; private set; }

    public FormLogin(ApiClientService apiClient, SesionLocalService sesionService)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _sesionService = sesionService;
        txtPassword.UseSystemPasswordChar = true;
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Completá email y contraseña.", "Campos requeridos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, auth, error) = await _apiClient.LoginAsync(email, password);
        if (!ok || auth is null)
        {
            MessageBox.Show(error, "Error de inicio de sesión",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var sesionExistente = _sesionService.CargarSesion();
        _sesionService.GuardarSesion(new DatosSesionLocal
        {
            UsuarioId = auth.UsuarioId,
            Email = auth.Email,
            TokenJwt = auth.TokenJwt,
            ExpiracionJwtUtc = auth.ExpiracionUtc,
            PinHash = sesionExistente?.UsuarioId == auth.UsuarioId ? sesionExistente.PinHash : null,
            UltimaSincronizacionUtc = sesionExistente?.UltimaSincronizacionUtc
        });

        LoginExitoso = true;
        DialogResult = DialogResult.OK;
        Close();
    }

    private async void btnRegistrar_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Ingresá email y contraseña para registrarte.", "Campos requeridos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, mensaje) = await _apiClient.RegistrarAsync(email, password);
        MessageBox.Show(mensaje, ok ? "Registro iniciado" : "Error",
            MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private async void btnVerificarCodigo_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string codigo = txtCodigo.Text.Trim();

        var (ok, mensaje) = await _apiClient.VerificarEmailAsync(email, codigo);
        MessageBox.Show(mensaje, ok ? "Email verificado" : "Error",
            MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private async void btnSolicitarCodigoRecuperacion_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(email))
        {
            MessageBox.Show("Ingresá tu email para enviar el código de recuperación.", "Campo requerido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, mensaje) = await _apiClient.SolicitarRecuperacionAsync(email);
        MessageBox.Show(mensaje, ok ? "Código enviado" : "Error",
            MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    private async void btnRestablecerPassword_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string codigo = txtCodigo.Text.Trim();
        string nuevaPassword = txtNuevaPassword.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nuevaPassword))
        {
            MessageBox.Show("Completá email, código y nueva contraseña.", "Campos requeridos",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, mensaje) = await _apiClient.RestablecerPasswordAsync(email, codigo, nuevaPassword);
        MessageBox.Show(mensaje, ok ? "Contraseña actualizada" : "Error",
            MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }
}