using Back_test.Business.DTOs;

namespace Back_test.Business.Interfaces;

public interface IClienteService
{
    Task<IEnumerable<ClienteDTO>> GetAllAsync();
    Task<ClienteDTO?> GetByIdAsync(int id);
    Task<ClienteDTO> CreateAsync(ClienteCreateDTO clienteDto);
    Task UpdateAsync(int id, ClienteUpdateDTO clienteDto);
    Task DeleteAsync(int id);
}
