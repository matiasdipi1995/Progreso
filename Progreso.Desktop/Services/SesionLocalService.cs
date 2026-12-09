using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Progreso.Desktop.Services;

public class DatosSesionLocal
{
    public Guid UsuarioId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string TokenJwt { get; set; } = string.Empty;
    public DateTime ExpiracionJwtUtc { get; set; }
    public string? PinHash { get; set; }
    public DateTime? UltimaSincronizacionUtc { get; set; }
}

public class SesionLocalService
{
    private readonly string _rutaSesion;

    public SesionLocalService()
    {
        string carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Progreso");
        Directory.CreateDirectory(carpeta);
        _rutaSesion = Path.Combine(carpeta, "sesion.json");
    }

    public DatosSesionLocal? CargarSesion()
    {
        if (!File.Exists(_rutaSesion))
            return null;

        string json = File.ReadAllText(_rutaSesion);
        return JsonSerializer.Deserialize<DatosSesionLocal>(json);
    }

    public void GuardarSesion(DatosSesionLocal sesion)
    {
        string json = JsonSerializer.Serialize(sesion, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_rutaSesion, json);
    }

    public void LimpiarSesion()
    {
        if (File.Exists(_rutaSesion))
            File.Delete(_rutaSesion);
    }

    public static string HashearPin(string pin)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(pin.Trim()));
        return Convert.ToHexString(bytes);
    }

    public bool ValidarPin(string pinIngresado)
    {
        var sesion = CargarSesion();
        if (sesion is null || string.IsNullOrWhiteSpace(sesion.PinHash))
            return false;

        return string.Equals(sesion.PinHash, HashearPin(pinIngresado), StringComparison.OrdinalIgnoreCase);
    }
}