namespace Back_test.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IRepository<Entities.Cliente>? _clientes;
    private IRepository<Entities.Tienda>? _tiendas;
    private IRepository<Entities.Articulo>? _articulos;
    private IRepository<Entities.ArticuloTienda>? _articulosTiendas;
    private IRepository<Entities.ClienteArticulo>? _clienteArticulos;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IRepository<Entities.Cliente> Clientes
    {
        get
        {
            _clientes ??= new Repository<Entities.Cliente>(_context);
            return _clientes;
        }
    }

    public IRepository<Entities.Tienda> Tiendas
    {
        get
        {
            _tiendas ??= new Repository<Entities.Tienda>(_context);
            return _tiendas;
        }
    }

    public IRepository<Entities.Articulo> Articulos
    {
        get
        {
            _articulos ??= new Repository<Entities.Articulo>(_context);
            return _articulos;
        }
    }

    public IRepository<Entities.ArticuloTienda> ArticulosTiendas 
    {
        get
        {
            _articulosTiendas ??= new Repository<Entities.ArticuloTienda>(_context);
            return _articulosTiendas;
        }
    }

    public IRepository<Entities.ClienteArticulo> ClienteArticulos
    {
        get
        {
            _clienteArticulos ??= new Repository<Entities.ClienteArticulo>(_context);
            return _clienteArticulos;
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
