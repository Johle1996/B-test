using Back_test.Business.DTOs;

namespace Back_test.Business.Interfaces;

public interface ITiendaService
{
    Task<IEnumerable<TiendaDTO>> GetAllAsync();
    Task<TiendaDTO?> GetByIdAsync(int id);
    Task<TiendaDTO> CreateAsync(TiendaCreateDTO tiendaDto);
    Task UpdateAsync(int id, TiendaUpdateDTO tiendaDto);
    Task DeleteAsync(int id);
}
