using Back_test.Business.DTOs;

namespace Back_test.Business.Interfaces;

public interface IArticuloService
{
    Task<IEnumerable<ArticuloDTO>> GetAllAsync();
    Task<ArticuloDTO?> GetByIdAsync(int id);
    Task<ArticuloDTO> CreateAsync(ArticuloCreateDTO articuloDto);
    Task UpdateAsync(int id, ArticuloUpdateDTO articuloDto);
    Task DeleteAsync(int id);
    Task<IEnumerable<ArticuloDTO>> GetByTiendaAsync(int tiendaId);
}
