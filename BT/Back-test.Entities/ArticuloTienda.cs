using System.ComponentModel.DataAnnotations.Schema;

namespace Back_test.Entities;

[Table("ArticulosTiendas")]
public class ArticuloTienda
{
    public int ArticuloTiendaId { get; set; }
    public int ArticuloId { get; set; }
    public int TiendaId { get; set; }
    public DateTime Fecha { get; set; }

    public Articulo Articulo { get; set; } = null!;
    public Tienda Tienda { get; set; } = null!;
}
