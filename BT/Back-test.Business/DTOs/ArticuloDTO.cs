using System.Text.Json.Serialization;

namespace Back_test.Business.DTOs;

public class ArticuloDTO
{
    public int ArticuloId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public decimal Precio { get; set; }
    public string Imagen { get; set; } = null!;
    public int Stock { get; set; }
}

public class ArticuloCreateDTO
{
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public decimal Precio { get; set; }

    [JsonPropertyName("image")]
    public string Imagen { get; set; } = null!;

    public int Stock { get; set; }
    public int TiendaId { get; set; }
}

public class ArticuloUpdateDTO
{
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string Imagen { get; set; } = string.Empty;
    public int Stock { get; set; }
}
