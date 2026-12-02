using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Application;

public record FacturaResumen(string Id, string Numero, string Cliente, string Email,
    decimal Valor, DateTime FechaVencimiento, EstadoFactura Estado);

public record ResumenFacturas(int Total, decimal ValorTotal,
    IReadOnlyDictionary<EstadoFactura, int> PorEstado, IReadOnlyList<FacturaResumen> Facturas);

public class ConsultaFacturas
{
    private readonly IFacturaRepository _facturas;
    private readonly IClienteRepository _clientes;

    public ConsultaFacturas(IFacturaRepository facturas, IClienteRepository clientes)
    {
        _facturas = facturas;
        _clientes = clientes;
    }

    public async Task<ResumenFacturas> ObtenerResumenAsync()
    {
        var facturas = await _facturas.ObtenerTodasAsync();
        var clientes = (await _clientes.ObtenerTodosAsync()).ToDictionary(c => c.Id);

        var filas = facturas.Select(f =>
        {
            clientes.TryGetValue(f.ClienteId, out var cliente);
            return new FacturaResumen(f.Id, f.Numero, cliente?.Nombre ?? "(sin cliente)",
                cliente?.Email ?? string.Empty, f.Valor, f.FechaVencimiento, f.Estado);
        }).ToList();

        var porEstado = filas.GroupBy(f => f.Estado).ToDictionary(g => g.Key, g => g.Count());

        return new ResumenFacturas(filas.Count, filas.Sum(f => f.Valor), porEstado, filas);
    }
}