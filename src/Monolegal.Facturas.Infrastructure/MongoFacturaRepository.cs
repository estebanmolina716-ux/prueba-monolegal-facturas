using MongoDB.Driver;
using Monolegal.Facturas.Application;
using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Infrastructure;

public class MongoFacturaRepository : IFacturaRepository
{
    private readonly IMongoCollection<Factura> _coleccion;

    public MongoFacturaRepository(IMongoDatabase baseDeDatos)
    {
        _coleccion = baseDeDatos.GetCollection<Factura>("facturas");
    }

    public async Task<IReadOnlyList<Factura>> ObtenerTodasAsync() =>
        await _coleccion.Find(_ => true).SortBy(f => f.Numero).ToListAsync();

    public async Task<IReadOnlyList<Factura>> ObtenerPendientesDeRecordatorioAsync()
    {
        var filtro = Builders<Factura>.Filter.In(f => f.Estado,
            new[] { EstadoFactura.PrimerRecordatorio, EstadoFactura.SegundoRecordatorio });
        return await _coleccion.Find(filtro).ToListAsync();
    }

    public Task ActualizarEstadoAsync(Factura factura) =>
        _coleccion.UpdateOneAsync(f => f.Id == factura.Id,
            Builders<Factura>.Update.Set(f => f.Estado, factura.Estado));
}