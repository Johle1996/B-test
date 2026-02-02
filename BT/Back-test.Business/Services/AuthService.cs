using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Back_test.Data;
using Back_test.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Back_test.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    public async Task<LoginResponseDTO?> LoginAsync(LoginDTO loginDto)
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        var cliente = clientes.FirstOrDefault(c => c.Email == loginDto.Email);

        if (cliente == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, cliente.PasswordHash))
        {
            return null;
        }

        var token = GenerateJwtToken(cliente);

        return new LoginResponseDTO
        {
            Token = token,
            Cliente = new ClienteDTO
            {
                ClienteId = cliente.ClienteId,
                Nombre = cliente.Nombre,
                Apellidos = cliente.Apellidos,
                Direccion = cliente.Direccion,
                Email = cliente.Email
            }
        };
    }

    public async Task<ClienteDTO?> RegisterAsync(ClienteCreateDTO clienteDto)
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        if (clientes.Any(c => c.Email == clienteDto.Email))
        {
            return null; 
        }

        var cliente = new Cliente
        {
            Nombre = clienteDto.Nombre,
            Apellidos = clienteDto.Apellidos,
            Direccion = clienteDto.Direccion,
            Email = clienteDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(clienteDto.PasswordHash)
        };

        await _unitOfWork.Clientes.AddAsync(cliente);

        return new ClienteDTO
        {
            ClienteId = cliente.ClienteId,
            Nombre = cliente.Nombre,
            Apellidos = cliente.Apellidos,
            Direccion = cliente.Direccion,
            Email = cliente.Email
        };
    }

    private string GenerateJwtToken(Cliente cliente)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, cliente.ClienteId.ToString()),
            new Claim(ClaimTypes.Email, cliente.Email),
            new Claim(ClaimTypes.Name, $"{cliente.Nombre} {cliente.Apellidos}")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "Back-test",
            audience: _configuration["Jwt:Audience"] ?? "Back-test",
            claims: claims,
            expires: DateTime.Now.AddHours(24),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
