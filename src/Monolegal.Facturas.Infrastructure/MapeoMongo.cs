using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Infrastructure;

public static class MapeoMongo
{
    private static bool _registrado;

    public static void Registrar()
    {
        if (_registrado) return;
        _registrado = true;

        var convenciones = new ConventionPack
        {
            new CamelCaseElementNameConvention(),
            new IgnoreExtraElementsConvention(true)
        };
        ConventionRegistry.Register("Convenciones", convenciones, _ => true);

        BsonSerializer.RegisterSerializer(typeof(EstadoFactura), new EstadoFacturaSerializer());

        BsonClassMap.RegisterClassMap<Factura>(mapa =>
        {
            mapa.AutoMap();
            mapa.MapProperty(f => f.Estado);
            mapa.MapProperty(f => f.Valor).SetSerializer(new DecimalSerializer(BsonType.Decimal128));
        });
    }
}