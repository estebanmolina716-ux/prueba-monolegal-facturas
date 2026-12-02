using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Application;

public interface IFacturaRepository
{
    Task<IReadOnlyList<Factura>> ObtenerTodasAsync();
    Task<IReadOnlyList<Factura>> ObtenerPendientesDeRecordatorioAsync();
    Task ActualizarEstadoAsync(Factura factura);
}