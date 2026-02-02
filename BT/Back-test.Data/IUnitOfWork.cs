namespace Back_test.Data;

public interface IUnitOfWork : IDisposable
{
    IRepository<Entities.Cliente> Clientes { get; }
    IRepository<Entities.Tienda> Tiendas { get; }
    IRepository<Entities.Articulo> Articulos { get; }
    IRepository<Entities.ArticuloTienda> ArticulosTiendas { get; }
    IRepository<Entities.ClienteArticulo> ClienteArticulos { get; }
    Task<int> SaveChangesAsync();
}
