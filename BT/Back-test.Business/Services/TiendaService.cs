using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Back_test.Data;
using Back_test.Entities;

namespace Back_test.Business.Services;

public class TiendaService : ITiendaService
{
    private readonly IUnitOfWork _unitOfWork;

    public TiendaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TiendaDTO>> GetAllAsync()
    {
        var tiendas = await _unitOfWork.Tiendas.GetAllAsync();
        return tiendas.Select(t => new TiendaDTO
        {
            TiendaId = t.TiendaId,
            Sucursal = t.Sucursal,
            Direccion = t.Direccion
        });
    }

    public async Task<TiendaDTO?> GetByIdAsync(int id)
    {
        var tienda = await _unitOfWork.Tiendas.GetByIdAsync(id);
        if (tienda == null) return null;

        return new TiendaDTO
        {
            TiendaId = tienda.TiendaId,
            Sucursal = tienda.Sucursal,
            Direccion = tienda.Direccion
        };
    }

    public async Task<TiendaDTO> CreateAsync(TiendaCreateDTO tiendaDto)
    {
        var tienda = new Tienda
        {
            Sucursal = tiendaDto.Sucursal,
            Direccion = tiendaDto.Direccion
        };

        await _unitOfWork.Tiendas.AddAsync(tienda);
        return new TiendaDTO
        {
            TiendaId = tienda.TiendaId,
            Sucursal = tienda.Sucursal,
            Direccion = tienda.Direccion
        };
    }

    public async Task UpdateAsync(int id, TiendaUpdateDTO tiendaDto)
    {
        var tienda = await _unitOfWork.Tiendas.GetByIdAsync(id);
        if (tienda == null)
            throw new KeyNotFoundException($"Tienda con ID {id} no encontrada");

        tienda.Sucursal = tiendaDto.Sucursal;
        tienda.Direccion = tiendaDto.Direccion;

        await _unitOfWork.Tiendas.UpdateAsync(tienda);
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Tiendas.DeleteAsync(id);
    }
}
