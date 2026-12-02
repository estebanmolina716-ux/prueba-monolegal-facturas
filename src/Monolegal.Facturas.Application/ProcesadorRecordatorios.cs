namespace Monolegal.Facturas.Application;

public record ResultadoProceso(int Procesadas, int Fallidas, IReadOnlyList<string> Detalle);

public class ProcesadorRecordatorios
{
    private readonly IFacturaRepository _facturas;
    private readonly IClienteRepository _clientes;
    private readonly IEmailService _email;

    public ProcesadorRecordatorios(IFacturaRepository facturas, IClienteRepository clientes, IEmailService email)
    {
        _facturas = facturas;
        _clientes = clientes;
        _email = email;
    }

    public async Task<ResultadoProceso> ProcesarAsync()
    {
        var pendientes = await _facturas.ObtenerPendientesDeRecordatorioAsync();
        var detalle = new List<string>();
        var procesadas = 0;
        var fallidas = 0;

        foreach (var factura in pendientes)
        {
            var cliente = await _clientes.ObtenerPorIdAsync(factura.ClienteId);
            if (cliente is null)
            {
                fallidas++;
                detalle.Add($"Factura {factura.Numero}: el cliente {factura.ClienteId} no existe.");
                continue;
            }

            try
            {
                var (asunto, mensaje) = MensajeRecordatorio.Para(factura, cliente);
                await _email.EnviarAsync(cliente.Email, asunto, mensaje);

                factura.AvanzarEstado();
                await _facturas.ActualizarEstadoAsync(factura);

                procesadas++;
                detalle.Add($"Factura {factura.Numero}: correo enviado a {cliente.Email}, nuevo estado {factura.Estado}.");
            }
            catch (Exception ex)
            {
                fallidas++;
                detalle.Add($"Factura {factura.Numero}: no se pudo procesar ({ex.Message}).");
            }
        }

        return new ResultadoProceso(procesadas, fallidas, detalle);
    }
}