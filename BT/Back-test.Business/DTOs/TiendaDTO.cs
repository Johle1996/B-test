namespace Back_test.Business.DTOs;

public class TiendaDTO
{
    public int TiendaId { get; set; }
    public string Sucursal { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}

public class TiendaCreateDTO
{
    public string Sucursal { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}

public class TiendaUpdateDTO
{
    public string Sucursal { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}
