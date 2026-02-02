using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Back_test.Data;
using Back_test.Entities;
using Microsoft.EntityFrameworkCore;

namespace Back_test.Business.Services;

public class ArticuloService : IArticuloService
{
    private readonly IUnitOfWork _unitOfWork;

    public ArticuloService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ArticuloDTO>> GetAllAsync()
    {
        var articulos = await _unitOfWork.Articulos.GetAllAsync();
        return articulos.Select(a => new ArticuloDTO
        {
            ArticuloId = a.ArticuloId,
            Codigo = a.Codigo,
            Descripcion = a.Descripcion,
            Precio = a.Precio,
            Imagen = a.Imagen,
            Stock = a.Stock
        });
    }

    public async Task<ArticuloDTO?> GetByIdAsync(int id)
    {
        var articulo = await _unitOfWork.Articulos.GetByIdAsync(id);
        if (articulo == null) return null;

        return new ArticuloDTO
        {
            ArticuloId = articulo.ArticuloId,
            Codigo = articulo.Codigo,
            Descripcion = articulo.Descripcion,
            Precio = articulo.Precio,
            Imagen = articulo.Imagen,
            Stock = articulo.Stock
        };
    }

    public async Task<ArticuloDTO> CreateAsync(ArticuloCreateDTO articuloDto)
    {
        var articulo = new Articulo
        {
            Codigo = articuloDto.Codigo,
            Descripcion = articuloDto.Descripcion,
            Precio = articuloDto.Precio,
            Imagen = articuloDto.Imagen,
            Stock = articuloDto.Stock
        };

        await _unitOfWork.Articulos.AddAsync(articulo);

        return new ArticuloDTO
        {
            ArticuloId = articulo.ArticuloId,
            Codigo = articulo.Codigo,
            Descripcion = articulo.Descripcion,
            Precio = articulo.Precio,
            Imagen = articulo.Imagen,
            Stock = articulo.Stock
        };
    }

    public async Task UpdateAsync(int id, ArticuloUpdateDTO articuloDto)
    {
        var articulo = await _unitOfWork.Articulos.GetByIdAsync(id);
        if (articulo == null)
            throw new KeyNotFoundException($"Articulo con ID {id} no encontrado");

        articulo.Codigo = articuloDto.Codigo;
        articulo.Descripcion = articuloDto.Descripcion;
        articulo.Precio = articuloDto.Precio;
        articulo.Imagen = articuloDto.Imagen;
        articulo.Stock = articuloDto.Stock;

        await _unitOfWork.Articulos.UpdateAsync(articulo);
    }

    public async Task DeleteAsync(int id)
    {
        var articulo = await _unitOfWork.Articulos.GetByIdAsync(id);
        if (articulo == null)
            throw new KeyNotFoundException($"Articulo con ID {id} no encontrado");

        var clienteArticulos = await _unitOfWork.ClienteArticulos.FindAsync(ca => ca.ArticuloId == id);
        foreach (var ca in clienteArticulos)
        {
            await _unitOfWork.ClienteArticulos.DeleteAsync(ca.ClienteArticuloId);
        }

        await _unitOfWork.Articulos.DeleteAsync(id);
    }

    public async Task<IEnumerable<ArticuloDTO>> GetByTiendaAsync(int tiendaId)
    {
        var articulos = await _unitOfWork.Articulos.GetAllAsync();

        return articulos.Select(a => new ArticuloDTO
        {
            ArticuloId = a.ArticuloId,
            Codigo = a.Codigo,
            Descripcion = a.Descripcion,
            Precio = a.Precio,
            Imagen = a.Imagen,
            Stock = a.Stock
        });
    }
}
