using System.ComponentModel.DataAnnotations;
using Panaderia;

namespace Api.DTOs;

public class PedidoRequest
{
    [Required(ErrorMessage = "El título es obligatorio")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "Máximo 100 caracteres")]
    public string NombreCliente { get; set; } = string.Empty;

    [Required(ErrorMessage = "El detalle es obligatoria")]
    public string Detalle { get; set; } = string.Empty;

    [Required]
    public TipoEntrega TipoEntrega { get; set; }
}
