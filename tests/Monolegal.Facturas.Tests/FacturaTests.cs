using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Tests;

public class FacturaTests
{
    [Fact]
    public void AvanzarEstado_DesdePrimerRecordatorio_PasaASegundoRecordatorio()
    {
        var factura = new Factura(EstadoFactura.PrimerRecordatorio);

        factura.AvanzarEstado();

        Assert.Equal(EstadoFactura.SegundoRecordatorio, factura.Estado);
    }

    [Fact]
    public void AvanzarEstado_DesdeSegundoRecordatorio_PasaADesactivado()
    {
        var factura = new Factura(EstadoFactura.SegundoRecordatorio);

        factura.AvanzarEstado();

        Assert.Equal(EstadoFactura.Desactivado, factura.Estado);
    }

    [Fact]
    public void AvanzarEstado_DesdeDesactivado_LanzaExcepcion()
    {
        var factura = new Factura(EstadoFactura.Desactivado);

        Assert.Throws<InvalidOperationException>(() => factura.AvanzarEstado());
    }
}