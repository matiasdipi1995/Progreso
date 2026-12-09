namespace Progreso.Core.Models;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool EmailVerificado { get; set; } = false;

    // Código de 6 dígitos para activar cuenta o recuperar contraseña
    public string? CodigoVerificacion { get; set; }
    public DateTime? ExpiracionCodigoUtc { get; set; }

    public DateTime FechaCreacionUtc { get; set; } = DateTime.UtcNow;
}