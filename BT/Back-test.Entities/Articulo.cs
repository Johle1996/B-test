namespace Back_test.Entities;

public class Articulo
{
    public int ArticuloId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public decimal Precio { get; set; }
    public string Imagen { get; set; } = null!;
    public int Stock { get; set; }

    public ICollection<ArticuloTienda> ArticulosTiendas { get; set; }
        = new List<ArticuloTienda>();
    public ICollection<ClienteArticulo> ClienteArticulos { get; set; }
        = new List<ClienteArticulo>();
}
