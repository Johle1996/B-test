using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Back_test.Data;
using Back_test.Entities;

namespace Back_test.Business.Services;

public class CarritoService : ICarritoService
{
    private readonly IUnitOfWork _unitOfWork;

    public CarritoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CarritoResponseDTO> GetCarritoAsync(int clienteId)
    {
        var clienteArticulos = await _unitOfWork.ClienteArticulos.FindAsync(ca => ca.ClienteId == clienteId);
        var articulos = await _unitOfWork.Articulos.GetAllAsync();

        var items = clienteArticulos.Select(ca =>
        {
            var articulo = articulos.FirstOrDefault(a => a.ArticuloId == ca.ArticuloId);
            return new CarritoDetalleDTO
            {
                Id = ca.ClienteArticuloId,
                Articulo = articulo != null ? new ArticuloDTO
                {
                    ArticuloId = articulo.ArticuloId,
                    Codigo = articulo.Codigo,
                    Descripcion = articulo.Descripcion,
                    Precio = articulo.Precio,
                    Imagen = articulo.Imagen,
                    Stock = articulo.Stock
                } : null!,
                Cantidad = ca.Cantidad,
                Subtotal = articulo != null ? articulo.Precio * ca.Cantidad : 0,
                Fecha = ca.Fecha
            };
        }).ToList();

        var total = items.Sum(i => i.Subtotal);

        return new CarritoResponseDTO
        {
            ClienteId = clienteId,
            Items = items,
            Total = total
        };
    }

    public async Task<CarritoDetalleDTO> AddItemAsync(int clienteId, CarritoItemDTO item)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(clienteId);
        if (cliente == null)
            throw new KeyNotFoundException($"El cliente con ID {clienteId} no existe. Regístrate primero en POST /api/Auth/register.");

        var articulo = await _unitOfWork.Articulos.GetByIdAsync(item.ArticuloId);
        if (articulo == null)
            throw new KeyNotFoundException($"Articulo con ID {item.ArticuloId} no encontrado");

        if (articulo.Stock < item.Cantidad)
            throw new InvalidOperationException("Stock insuficiente");

        var clienteArticulo = new ClienteArticulo
        {
            ClienteId = clienteId,
            ArticuloId = item.ArticuloId,
            Cantidad = item.Cantidad,
            Fecha = DateTime.Now
        };

        await _unitOfWork.ClienteArticulos.AddAsync(clienteArticulo);

        return new CarritoDetalleDTO
        {
            Id = clienteArticulo.ClienteArticuloId,
            Articulo = new ArticuloDTO
            {
                ArticuloId = articulo.ArticuloId,
                Codigo = articulo.Codigo,
                Descripcion = articulo.Descripcion,
                Precio = articulo.Precio,
                Imagen = articulo.Imagen,
                Stock = articulo.Stock
            },
            Cantidad = item.Cantidad,
            Subtotal = articulo.Precio * item.Cantidad,
            Fecha = clienteArticulo.Fecha
        };
    }

    public async Task RemoveItemAsync(int clienteId, int itemId)
    {
        var clienteArticulo = await _unitOfWork.ClienteArticulos.GetByIdAsync(itemId);
        if (clienteArticulo == null || clienteArticulo.ClienteId != clienteId)
            throw new KeyNotFoundException("Item no encontrado en el carrito");

        await _unitOfWork.ClienteArticulos.DeleteAsync(itemId);
    }

    public async Task ClearCarritoAsync(int clienteId)
    {
        var clienteArticulos = await _unitOfWork.ClienteArticulos.FindAsync(ca => ca.ClienteId == clienteId);
        foreach (var item in clienteArticulos)
        {
            await _unitOfWork.ClienteArticulos.DeleteAsync(item.ClienteArticuloId);
        }
    }

    public async Task<ClienteArticuloDTO> ComprarAsync(int clienteId, int articuloId, int cantidad)
    {
        var articulo = await _unitOfWork.Articulos.GetByIdAsync(articuloId);
        if (articulo == null)
            throw new KeyNotFoundException($"Articulo con ID {articuloId} no encontrado");

        if (articulo.Stock < cantidad)
            throw new InvalidOperationException("Stock insuficiente");

        articulo.Stock -= cantidad;
        await _unitOfWork.Articulos.UpdateAsync(articulo);

        var clienteArticulo = new ClienteArticulo
        {
            ClienteId = clienteId,
            ArticuloId = articuloId,
            Cantidad = cantidad,
            Fecha = DateTime.Now
        };

        await _unitOfWork.ClienteArticulos.AddAsync(clienteArticulo);

        return new ClienteArticuloDTO
        {
            Id = clienteArticulo.ClienteArticuloId,
            ClienteId = clienteArticulo.ClienteId,
            ArticuloId = clienteArticulo.ArticuloId,
            Fecha = clienteArticulo.Fecha,
            Cantidad = clienteArticulo.Cantidad
        };
    }
}
