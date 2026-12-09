using System.Security.Cryptography;
using System.Text;
using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace Progreso.Mobile.Services;

public class MobileSessionService
{
    private const string KeyUsuarioId = "progreso_usuario_id";
    private const string KeyEmail = "progreso_email";
    private const string KeyTokenJwt = "progreso_token_jwt";
    private const string KeyPinHash = "progreso_pin_hash";
    private const string KeyUltimaSync = "progreso_ultima_sync_utc";

    public Guid? UsuarioId
    {
        get
        {
            string raw = Preferences.Default.Get(KeyUsuarioId, string.Empty);
            return Guid.TryParse(raw, out Guid id) ? id : null;
        }
    }

    public string Email => Preferences.Default.Get(KeyEmail, string.Empty);
    public string TokenJwt => Preferences.Default.Get(KeyTokenJwt, string.Empty);
    public bool TienePinConfigurado => !string.IsNullOrWhiteSpace(Preferences.Default.Get(KeyPinHash, string.Empty));

    public DateTime? UltimaSincronizacionUtc
    {
        get
        {
            string raw = Preferences.Default.Get(KeyUltimaSync, string.Empty);
            return DateTime.TryParse(raw, out DateTime dt) ? dt.ToUniversalTime() : null;
        }
        set => Preferences.Default.Set(KeyUltimaSync, value?.ToString("O") ?? string.Empty);
    }

    public void GuardarSesion(Guid usuarioId, string email, string tokenJwt)
    {
        Preferences.Default.Set(KeyUsuarioId, usuarioId.ToString());
        Preferences.Default.Set(KeyEmail, email);
        Preferences.Default.Set(KeyTokenJwt, tokenJwt);
    }

    public void GuardarPin(string pinCuatroDigitos)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(pinCuatroDigitos.Trim()));
        Preferences.Default.Set(KeyPinHash, Convert.ToHexString(hash));
    }

    public bool ValidarPin(string pinCuatroDigitos)
    {
        string guardado = Preferences.Default.Get(KeyPinHash, string.Empty);
        if (string.IsNullOrWhiteSpace(guardado)) return false;

        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(pinCuatroDigitos.Trim()));
        return string.Equals(guardado, Convert.ToHexString(hash), StringComparison.OrdinalIgnoreCase);
    }

    public async Task<bool> AutenticarConHuellaAsync(string motivo = "Desbloquear Progreso")
    {
        var disponibilidad = await CrossFingerprint.Current.GetAvailabilityAsync();
        if (disponibilidad != FingerprintAvailability.Available)
            return false;

        var request = new AuthenticationRequestConfiguration("Progreso", motivo)
        {
            AllowAlternativeAuthentication = false,
            CancelTitle = "Cancelar"
        };

        var resultado = await CrossFingerprint.Current.AuthenticateAsync(request);
        return resultado.Authenticated;
    }

    public void LimpiarSesionLocal()
    {
        Preferences.Default.Remove(KeyUsuarioId);
        Preferences.Default.Remove(KeyEmail);
        Preferences.Default.Remove(KeyTokenJwt);
        Preferences.Default.Remove(KeyPinHash);
        Preferences.Default.Remove(KeyUltimaSync);
    }
}