using System;
using System.Collections.Generic;
using System.Linq;
using Panaderia.Data;

namespace Panaderia;

public class PanaderiaService
{
    private readonly PanaderiaRepository _repository;

    public PanaderiaService()
    {
        _repository = new PanaderiaRepository("pedidos.json");
    }

    public PanaderiaService(string rutaArchivo)
    {
        _repository = new PanaderiaRepository(rutaArchivo);
    }

    public List<Pedidos> ObtenerTodos()
    {
        return _repository.ObtenerTodos();
    }

    public Pedidos? ObtenerPorId(int id)
    {
        return ObtenerTodos().FirstOrDefault(t => t.Id == id);
    }

    public Pedidos Crear(string nombreCliente, string detalle, TipoEntrega tipoEntrega)
    {
        ValidarNombreCliente(nombreCliente);
        ValidarDetalle(detalle);

        var pedidos = ObtenerTodos();

        int nuevoId = pedidos.Count == 0
            ? 1
            : pedidos.Max(t => t.Id) + 1;

        Pedidos pedido = new()
        {
            Id = nuevoId,
            NombreCliente = nombreCliente,
            Detalle = detalle,
            Entrega = tipoEntrega,
            Estado = EstadoPedido.Recibido,
            FechaCreacion = DateTime.Now
        };

        pedidos.Add(pedido);

        _repository.GuardarTodos(pedidos);

        return pedido;
    }

    public void TomarPedidos(int id)
    {
        CambiarEstado(id, EstadoPedido.Recibido, EstadoPedido.EnPreparacion);
    }

    public void PrepararPedido(int id)
    {
        CambiarEstado(id, EstadoPedido.EnPreparacion, EstadoPedido.Listo);
    }

    public void EntregarPedido(int id)
    {
        CambiarEstado(id, EstadoPedido.Listo, EstadoPedido.Entregado);
    }

    public List<Pedidos> ObtenerPorEstado(EstadoPedido estado)
    {
        return ObtenerTodos()
            .Where(t => t.Estado == estado)
            .ToList();
    }

    public List<Pedidos> BuscarPorCliente(string texto)
    {
        return ObtenerTodos()
            .Where(t => (t.NombreCliente ?? string.Empty)
                .Contains(texto, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private void CambiarEstado(int id,
        EstadoPedido estadoActual,
        EstadoPedido nuevoEstado)
    {
        var pedidos = ObtenerTodos();

        var pedido = pedidos.FirstOrDefault(t => t.Id == id);

        if (pedido == null)
            return;

        if (pedido.Estado == EstadoPedido.Entregado)
            throw new InvalidOperationException(
                "No puede modificarse un ticket cerrado.");

        if (pedido.Estado != estadoActual)
            throw new InvalidOperationException(
                "Transición de estado inválida.");

        pedido.Estado = nuevoEstado;

        _repository.GuardarTodos(pedidos);
    }

    private void ValidarNombreCliente(string nombreCliente)
    {
        if (string.IsNullOrWhiteSpace(nombreCliente))
            throw new ArgumentException("El nombre es obligatorio.");

        if (nombreCliente.Length > 100)
            throw new ArgumentException("Máximo 100 caracteres.");
    }

    private void ValidarDetalle(string detalle)
    {
        if (string.IsNullOrWhiteSpace(detalle))
            throw new ArgumentException("Detalle obligatoria.");
    }
}