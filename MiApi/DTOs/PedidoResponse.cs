using Panaderia;

namespace Api.DTOs;

public class PedidoResponse
{
    public int Id { get; set; }
    public string ?NombreCliente { get; set; } = string.Empty;
    public string ?Detalle { get; set; } = string.Empty;
    public TipoEntrega TipoEntrega { get; set; }
    public EstadoPedido Estado { get; set; }
    public DateTime FechaCreacion { get; set; }
}
