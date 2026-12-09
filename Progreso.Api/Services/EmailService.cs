using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Progreso.Api.Services;

public interface IEmailService
{
    Task EnviarCodigoAsync(string emailDestino, string asunto, string codigo, string detalleAccion);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnviarCodigoAsync(string emailDestino, string asunto, string codigo, string detalleAccion)
    {
        string host = _configuration["Smtp:Host"]
            ?? throw new InvalidOperationException("Falta Smtp:Host");
        int port = int.Parse(_configuration["Smtp:Port"] ?? "587");
        string senderEmail = _configuration["Smtp:SenderEmail"]
            ?? throw new InvalidOperationException("Falta Smtp:SenderEmail");
        string senderName = _configuration["Smtp:SenderName"] ?? "Progreso";
        string password = _configuration["Smtp:Password"]
            ?? throw new InvalidOperationException("Falta Smtp:Password");

        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(senderName, senderEmail));
        mensaje.To.Add(MailboxAddress.Parse(emailDestino));
        mensaje.Subject = asunto;

        mensaje.Body = new TextPart("plain")
        {
            Text =
                $"Hola,\n\n" +
                $"Tu código para {detalleAccion} en Progreso es: {codigo}\n" +
                $"Este código vence en 15 minutos.\n\n" +
                $"Si no solicitaste este código, ignorá este correo."
        };

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(host, port, SecureSocketOptions.StartTls);
        await cliente.AuthenticateAsync(senderEmail, password);
        await cliente.SendAsync(mensaje);
        await cliente.DisconnectAsync(true);
    }
}