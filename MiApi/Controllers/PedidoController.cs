using Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Panaderia;

namespace MiApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly PanaderiaService _service;

    public PedidoController(PanaderiaService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<IEnumerable<PedidoResponse>> ObtenerTodos()
    {
        return Ok(_service.ObtenerTodos().Select(p => p.ApanaderiaResponse()));
    }

    [HttpGet("{id:int}")]
    public ActionResult<PedidoResponse> ObtenerPorId(int id)
    {
        var pedido = _service.ObtenerPorId(id);

        return pedido is null
            ? NotFound()
            : Ok(pedido.ApanaderiaResponse());
    }

    [HttpPost]
    public ActionResult<PedidoResponse> Crear(PedidoRequest request)
    {
        var pedido = _service.Crear(
            request.NombreCliente,
            request.Detalle,
            request.TipoEntrega);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = pedido.Id },
            pedido.ApanaderiaResponse());
    }
}