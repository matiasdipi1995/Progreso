using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Progreso.Api.Data;
using Progreso.Api.Services;
using Progreso.Core.Models;

namespace Progreso.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ProgresoDbContext _db;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public AuthController(ProgresoDbContext db, IEmailService emailService, IConfiguration configuration)
    {
        _db = db;
        _emailService = emailService;
        _configuration = configuration;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registrar([FromBody] RegistroRequest request)
    {
        string emailNormalizado = request.Email.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(emailNormalizado) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Email y contraseña obligatorios.");

        bool existe = await _db.Usuarios.AnyAsync(u => u.Email == emailNormalizado);
        if (existe)
            return Conflict("Ya existe una cuenta con ese email.");

        string codigo = GenerarCodigoSeisDigitos();

        var usuario = new Usuario
        {
            Email = emailNormalizado,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            EmailVerificado = false,
            CodigoVerificacion = codigo,
            ExpiracionCodigoUtc = DateTime.UtcNow.AddMinutes(15)
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        await _emailService.EnviarCodigoAsync(
            usuario.Email,
            "Verificá tu cuenta en Progreso",
            codigo,
            "verificar tu cuenta");

        return Ok("Cuenta creada. Revisá tu email para ingresar el código de verificación.");
    }

    [HttpPost("verificar-email")]
    public async Task<IActionResult> VerificarEmail([FromBody] VerificarEmailRequest request)
    {
        string emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);

        if (usuario is null)
            return NotFound("Usuario no encontrado.");

        if (!CodigoValido(usuario, request.Codigo))
            return BadRequest("Código inválido o vencido.");

        usuario.EmailVerificado = true;
        usuario.CodigoVerificacion = null;
        usuario.ExpiracionCodigoUtc = null;
        await _db.SaveChangesAsync();

        return Ok("Email verificado correctamente. Ya podés iniciar sesión.");
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        string emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);

        if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
            return Unauthorized("Credenciales inválidas.");

        if (!usuario.EmailVerificado)
            return Unauthorized("Primero debés verificar tu email con el código enviado.");

        DateTime expiracionUtc = DateTime.UtcNow.AddDays(30);
        string token = GenerarJwt(usuario, expiracionUtc);

        return Ok(new AuthResponse(usuario.Id, usuario.Email, token, expiracionUtc));
    }

    [HttpPost("solicitar-recuperacion")]
    public async Task<IActionResult> SolicitarRecuperacion([FromBody] SolicitarRecuperacionRequest request)
    {
        string emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);

        if (usuario is not null)
        {
            string codigo = GenerarCodigoSeisDigitos();
            usuario.CodigoVerificacion = codigo;
            usuario.ExpiracionCodigoUtc = DateTime.UtcNow.AddMinutes(15);
            await _db.SaveChangesAsync();

            await _emailService.EnviarCodigoAsync(
                usuario.Email,
                "Recuperar contraseña en Progreso",
                codigo,
                "restablecer tu contraseña");
        }

        return Ok("Si el correo existe, enviamos un código de recuperación.");
    }

    [HttpPost("restablecer-password")]
    public async Task<IActionResult> RestablecerPassword([FromBody] RestablecerPasswordRequest request)
    {
        string emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Email == emailNormalizado);

        if (usuario is null)
            return NotFound("Usuario no encontrado.");

        if (!CodigoValido(usuario, request.Codigo))
            return BadRequest("Código inválido o vencido.");

        usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NuevaPassword);
        usuario.CodigoVerificacion = null;
        usuario.ExpiracionCodigoUtc = null;
        await _db.SaveChangesAsync();

        return Ok("Contraseña actualizada correctamente.");
    }

    private static bool CodigoValido(Usuario usuario, string codigoIngresado)
    {
        if (string.IsNullOrWhiteSpace(usuario.CodigoVerificacion) || usuario.ExpiracionCodigoUtc is null)
            return false;

        if (DateTime.UtcNow > usuario.ExpiracionCodigoUtc.Value)
            return false;

        return usuario.CodigoVerificacion == codigoIngresado.Trim();
    }

    private static string GenerarCodigoSeisDigitos()
    {
        int numero = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return numero.ToString("D6");
    }

    private string GenerarJwt(Usuario usuario, DateTime expiracionUtc)
    {
        string clave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt:Key");
        string issuer = _configuration["Jwt:Issuer"] ?? "Progreso.Api";
        string audience = _configuration["Jwt:Audience"] ?? "Progreso.Clients";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));
        var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiracionUtc,
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}