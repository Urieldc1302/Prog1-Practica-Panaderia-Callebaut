namespace Panaderia;

public class Pedidos
{
    public int Id {get; set;}
    public string ?NombreCliente {get; set;}
    public string ?Detalle {get; set;}
    public TipoEntrega Entrega {get; set;}
    public EstadoPedido Estado { get; set; }
    public DateTime FechaCreacion {get; set;}
}
