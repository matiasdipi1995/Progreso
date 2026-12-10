using Progreso.Desktop.Services;

namespace Progreso.Desktop;

public partial class FormPin : Form
{
    private readonly SesionLocalService _sesionService;
    private readonly bool _modoCrearPin;

    public bool Autenticado { get; private set; }

    public FormPin(SesionLocalService sesionService, bool modoCrearPin)
    {
        InitializeComponent();
        _sesionService = sesionService;
        _modoCrearPin = modoCrearPin;

        Text = _modoCrearPin ? "Configurar PIN de 4 dígitos" : "Ingresar PIN";
        txtPin.MaxLength = 4;
        txtPin.PasswordChar = '●';
        AcceptButton = btnConfirmar;
        ActiveControl = txtPin;
    }

    private void btnConfirmar_Click(object? sender, EventArgs e)
    {
        string pin = txtPin.Text.Trim();
        if (pin.Length != 4 || !pin.All(char.IsDigit))
        {
            MessageBox.Show("Ingresá un PIN numérico de exactamente 4 dígitos.", "PIN inválido",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_modoCrearPin)
        {
            var sesion = _sesionService.CargarSesion();
            if (sesion is null)
            {
                MessageBox.Show("No hay una sesión activa para asociar el PIN.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            sesion.PinHash = SesionLocalService.HashearPin(pin);
            _sesionService.GuardarSesion(sesion);
            Autenticado = true;
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            if (_sesionService.ValidarPin(pin))
            {
                Autenticado = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("PIN incorrecto.", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPin.Clear();
                txtPin.Focus();
            }
        }
    }
}