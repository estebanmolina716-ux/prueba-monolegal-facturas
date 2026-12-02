using MongoDB.Driver;
using Monolegal.Facturas.Application;
using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Infrastructure;

public class MongoClienteRepository : IClienteRepository
{
    private readonly IMongoCollection<Cliente> _coleccion;

    public MongoClienteRepository(IMongoDatabase baseDeDatos)
    {
        _coleccion = baseDeDatos.GetCollection<Cliente>("clientes");
    }

    public async Task<IReadOnlyList<Cliente>> ObtenerTodosAsync() =>
        await _coleccion.Find(_ => true).SortBy(c => c.Nombre).ToListAsync();

    public async Task<Cliente?> ObtenerPorIdAsync(string id) =>
        await _coleccion.Find(c => c.Id == id).FirstOrDefaultAsync();
}