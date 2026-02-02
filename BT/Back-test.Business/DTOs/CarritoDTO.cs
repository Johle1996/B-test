namespace Back_test.Business.DTOs;

public class CarritoItemDTO
{
    public int ClienteId { get; set; }
    public int ArticuloId { get; set; }
    public int Cantidad { get; set; }
}

public class CarritoResponseDTO
{
    public int ClienteId { get; set; }
    public List<CarritoDetalleDTO> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class CarritoDetalleDTO
{
    public int Id { get; set; }
    public ArticuloDTO Articulo { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
    public DateTime Fecha { get; set; }
}
