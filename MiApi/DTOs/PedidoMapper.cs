using Panaderia;

namespace Api.DTOs;

public static class PanaderiaMapper
{
    public static PedidoResponse ApanaderiaResponse(this Pedidos pedido)
    {
        return new PedidoResponse
        {
            Id = pedido.Id,
            NombreCliente = pedido.NombreCliente,
            Detalle = pedido.Detalle,
            TipoEntrega = pedido.Entrega,
            Estado = pedido.Estado,
            FechaCreacion = pedido.FechaCreacion
        };
    }
}
