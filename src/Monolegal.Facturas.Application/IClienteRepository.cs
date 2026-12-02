using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Application;

public interface IClienteRepository
{
    Task<IReadOnlyList<Cliente>> ObtenerTodosAsync();
    Task<Cliente?> ObtenerPorIdAsync(string id);
}