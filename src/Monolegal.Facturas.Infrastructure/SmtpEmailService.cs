using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Monolegal.Facturas.Application;

namespace Monolegal.Facturas.Infrastructure;

public class SmtpEmailService : IEmailService
{
    private readonly SmtpSettings _config;
    private DateTime? _ultimoEnvio;

    public SmtpEmailService(SmtpSettings config)
    {
        _config = config;
    }

    public async Task EnviarAsync(string destinatario, string asunto, string mensaje)
    {
        await EsperarLimiteDelProveedorAsync();

        var correo = new MimeMessage();
        correo.From.Add(MailboxAddress.Parse(_config.Remitente));
        correo.To.Add(MailboxAddress.Parse(destinatario));
        correo.Subject = asunto;
        correo.Body = new TextPart("plain") { Text = mensaje };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config.Host, _config.Puerto, SecureSocketOptions.StartTlsWhenAvailable);
        await smtp.AuthenticateAsync(_config.Usuario, _config.Clave);
        await smtp.SendAsync(correo);
        await smtp.DisconnectAsync(true);

        _ultimoEnvio = DateTime.UtcNow;
    }

    // Espera solo el tiempo que falte desde el envío anterior (límite del proveedor de correo).
    private async Task EsperarLimiteDelProveedorAsync()
    {
        if (_ultimoEnvio is not { } ultimo) return;

        var espera = TimeSpan.FromMilliseconds(_config.PausaEntreEnviosMs) - (DateTime.UtcNow - ultimo);
        if (espera > TimeSpan.Zero)
        {
            await Task.Delay(espera);
        }
    }
}