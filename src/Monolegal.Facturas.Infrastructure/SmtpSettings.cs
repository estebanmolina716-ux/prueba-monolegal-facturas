namespace Monolegal.Facturas.Infrastructure;

public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Puerto { get; set; } = 2525;
    public string Usuario { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string Remitente { get; set; } = "cobranza@monolegal.test";
    public int PausaEntreEnviosMs { get; set; } = 1500;
}