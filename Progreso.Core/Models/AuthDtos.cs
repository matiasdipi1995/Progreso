namespace Progreso.Core.Models;

public record RegistroRequest(string Email, string Password);
public record VerificarEmailRequest(string Email, string Codigo);
public record LoginRequest(string Email, string Password);
public record SolicitarRecuperacionRequest(string Email);
public record RestablecerPasswordRequest(string Email, string Codigo, string NuevaPassword);
public record AuthResponse(Guid UsuarioId, string Email, string TokenJwt, DateTime ExpiracionUtc);