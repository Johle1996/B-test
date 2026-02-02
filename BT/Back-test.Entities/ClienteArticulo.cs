namespace Back_test.Entities;

public class ClienteArticulo
{
    public int ClienteArticuloId { get; set; }
    public int ClienteId { get; set; }
    public int ArticuloId { get; set; }
    public DateTime Fecha { get; set; }
    public int Cantidad { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;
    public virtual Articulo Articulo { get; set; } = null!;
}
