using Moq;
using Monolegal.Facturas.Application;
using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Tests;

public class ProcesadorRecordatoriosTests
{
    private readonly Mock<IFacturaRepository> _facturas = new();
    private readonly Mock<IClienteRepository> _clientes = new();
    private readonly Mock<IEmailService> _email = new();
    private readonly Cliente _cliente = new() { Id = "c1", Nombre = "Ana", Email = "ana@correo.com" };

    private ProcesadorRecordatorios CrearProcesador(params Factura[] facturas)
    {
        _facturas.Setup(r => r.ObtenerPendientesDeRecordatorioAsync()).ReturnsAsync(facturas.ToList());
        _clientes.Setup(r => r.ObtenerPorIdAsync("c1")).ReturnsAsync(_cliente);
        return new ProcesadorRecordatorios(_facturas.Object, _clientes.Object, _email.Object);
    }

    private static Factura NuevaFactura(EstadoFactura estado, string clienteId = "c1") =>
        new(estado) { Id = "f1", ClienteId = clienteId, Numero = "FAC-001", Valor = 150000 };

    [Fact]
    public async Task Procesar_PrimerRecordatorio_EnviaCorreoYPasaASegundo()
    {
        var procesador = CrearProcesador(NuevaFactura(EstadoFactura.PrimerRecordatorio));

        var resultado = await procesador.ProcesarAsync();

        _email.Verify(e => e.EnviarAsync("ana@correo.com", It.IsAny<string>(),
            It.Is<string>(m => m.Contains("segundo recordatorio"))), Times.Once);
        _facturas.Verify(r => r.ActualizarEstadoAsync(
            It.Is<Factura>(f => f.Estado == EstadoFactura.SegundoRecordatorio)), Times.Once);
        Assert.Equal(1, resultado.Procesadas);
    }

    [Fact]
    public async Task Procesar_SegundoRecordatorio_EnviaCorreoYPasaADesactivado()
    {
        var procesador = CrearProcesador(NuevaFactura(EstadoFactura.SegundoRecordatorio));

        await procesador.ProcesarAsync();

        _email.Verify(e => e.EnviarAsync("ana@correo.com", It.IsAny<string>(),
            It.Is<string>(m => m.Contains("será desactivado"))), Times.Once);
        _facturas.Verify(r => r.ActualizarEstadoAsync(
            It.Is<Factura>(f => f.Estado == EstadoFactura.Desactivado)), Times.Once);
    }

    [Fact]
    public async Task Procesar_SiFallaElCorreo_NoActualizaElEstado()
    {
        var procesador = CrearProcesador(NuevaFactura(EstadoFactura.PrimerRecordatorio));
        _email.Setup(e => e.EnviarAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
              .ThrowsAsync(new Exception("Servidor de correo caído"));

        var resultado = await procesador.ProcesarAsync();

        _facturas.Verify(r => r.ActualizarEstadoAsync(It.IsAny<Factura>()), Times.Never);
        Assert.Equal(1, resultado.Fallidas);
    }

    [Fact]
    public async Task Procesar_ClienteInexistente_NoEnviaCorreo()
    {
        var procesador = CrearProcesador(NuevaFactura(EstadoFactura.PrimerRecordatorio, clienteId: "no-existe"));

        var resultado = await procesador.ProcesarAsync();

        _email.Verify(e => e.EnviarAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        Assert.Equal(1, resultado.Fallidas);
    }
}