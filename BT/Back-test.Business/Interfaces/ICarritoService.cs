using Back_test.Business.DTOs;

namespace Back_test.Business.Interfaces;

public interface ICarritoService
{
    Task<CarritoResponseDTO> GetCarritoAsync(int clienteId);
    Task<CarritoDetalleDTO> AddItemAsync(int clienteId, CarritoItemDTO item);
    Task RemoveItemAsync(int clienteId, int itemId);
    Task ClearCarritoAsync(int clienteId);
    Task<ClienteArticuloDTO> ComprarAsync(int clienteId, int articuloId, int cantidad);
}

public class ClienteArticuloDTO
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ArticuloId { get; set; }
    public DateTime Fecha { get; set; }
    public int Cantidad { get; set; }
}
