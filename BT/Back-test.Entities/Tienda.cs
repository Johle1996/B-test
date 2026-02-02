namespace Back_test.Entities;

public class Tienda
{
    public int TiendaId { get; set; }
    public string Sucursal { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    
    public virtual ICollection<ArticuloTienda> ArticulosTiendas { get; set; } = new List<ArticuloTienda>();
}
