using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Infrastructure;

public class EstadoFacturaSerializer : SerializerBase<EstadoFactura>
{
    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, EstadoFactura value)
        => context.Writer.WriteString(value.ToString().ToLowerInvariant());

    public override EstadoFactura Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
        => Enum.Parse<EstadoFactura>(context.Reader.ReadString(), ignoreCase: true);
}