using Back_test.Business.DTOs;
using Back_test.Business.Interfaces;
using Back_test.Data;
using Back_test.Entities;
using Microsoft.EntityFrameworkCore;

namespace Back_test.Business.Services;

public class ClienteService : IClienteService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ClienteDTO>> GetAllAsync()
    {
        var clientes = await _unitOfWork.Clientes.GetAllAsync();
        return clientes.Select(c => new ClienteDTO
        {
            ClienteId = c.ClienteId,
            Nombre = c.Nombre,
            Apellidos = c.Apellidos,
            Direccion = c.Direccion,
            Email = c.Email
        });
    }

    public async Task<ClienteDTO?> GetByIdAsync(int id)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null) return null;

        return new ClienteDTO
        {
            ClienteId = cliente.ClienteId,
            Nombre = cliente.Nombre,
            Apellidos = cliente.Apellidos,
            Direccion = cliente.Direccion,
            Email = cliente.Email
        };
    }

    public async Task<ClienteDTO> CreateAsync(ClienteCreateDTO clienteDto)
    {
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

    public async Task UpdateAsync(int id, ClienteUpdateDTO clienteDto)
    {
        var cliente = await _unitOfWork.Clientes.GetByIdAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException($"Cliente con ID {id} no encontrado");

        cliente.Nombre = clienteDto.Nombre;
        cliente.Apellidos = clienteDto.Apellidos;
        cliente.Direccion = clienteDto.Direccion;

        await _unitOfWork.Clientes.UpdateAsync(cliente);
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Clientes.DeleteAsync(id);
    }
}
