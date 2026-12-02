namespace Monolegal.Facturas.Domain;

public class Factura
{
    public string Id { get; set; } = string.Empty;
    public string ClienteId { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public EstadoFactura Estado { get; private set; }

    public Factura() { }

    public Factura(EstadoFactura estadoInicial)
    {
        Estado = estadoInicial;
    }

    public void AvanzarEstado()
    {
        Estado = Estado switch
        {
            EstadoFactura.PrimerRecordatorio => EstadoFactura.SegundoRecordatorio,
            EstadoFactura.SegundoRecordatorio => EstadoFactura.Desactivado,
            _ => throw new InvalidOperationException(
                $"La factura {Numero} ya está desactivada y no puede avanzar de estado.")
        };
    }
}