using Back_test.Business.DTOs;

namespace Back_test.Business.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDTO?> LoginAsync(LoginDTO loginDto);
    Task<ClienteDTO?> RegisterAsync(ClienteCreateDTO clienteDto);
}
