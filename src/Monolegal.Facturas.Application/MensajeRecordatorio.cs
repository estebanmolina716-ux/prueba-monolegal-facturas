using Monolegal.Facturas.Domain;

namespace Monolegal.Facturas.Application;

public static class MensajeRecordatorio
{
    public static (string Asunto, string Mensaje) Para(Factura factura, Cliente cliente) =>
        factura.Estado switch
        {
            EstadoFactura.PrimerRecordatorio => (
                $"Factura {factura.Numero}: segundo recordatorio",
                $"Hola {cliente.Nombre}, le informamos que su factura {factura.Numero} " +
                $"por valor de ${factura.Valor:N0} ha pasado a segundo recordatorio. " +
                "Le invitamos a realizar el pago para evitar la desactivación del servicio."),

            EstadoFactura.SegundoRecordatorio => (
                $"Factura {factura.Numero}: aviso de desactivación",
                $"Hola {cliente.Nombre}, su factura {factura.Numero} " +
                $"por valor de ${factura.Valor:N0} continúa pendiente, por lo que su servicio será desactivado."),

            _ => throw new InvalidOperationException(
                $"La factura {factura.Numero} no requiere recordatorio.")
        };
}