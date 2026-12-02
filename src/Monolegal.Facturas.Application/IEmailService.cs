namespace Monolegal.Facturas.Application;

public interface IEmailService
{
    Task EnviarAsync(string destinatario, string asunto, string mensaje);
}