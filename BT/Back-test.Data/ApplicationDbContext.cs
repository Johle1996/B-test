using Microsoft.EntityFrameworkCore;
using Back_test.Entities;

namespace Back_test.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Tienda> Tiendas { get; set; }
    public DbSet<Articulo> Articulos { get; set; }
    public DbSet<ArticuloTienda> ArticulosTiendas { get; set; }
    public DbSet<ClienteArticulo> ClienteArticulos { get; set; }

 protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Cliente>(entity =>
    {
        entity.ToTable("Clientes");
        entity.HasKey(e => e.ClienteId);

        entity.Property(e => e.Nombre)
              .IsRequired()
              .HasMaxLength(100);

        entity.Property(e => e.Apellidos)
              .IsRequired()
              .HasMaxLength(100);

        entity.Property(e => e.Direccion)
              .IsRequired()
              .HasMaxLength(200);

        entity.Property(e => e.Email)
              .IsRequired()
              .HasMaxLength(100)
              .HasColumnName("Correo");

        entity.Property(e => e.PasswordHash)
              .IsRequired()
              .HasMaxLength(255);

        entity.HasIndex(e => e.Email).IsUnique();
    });

    modelBuilder.Entity<Tienda>(entity =>
    {
        entity.ToTable("Tiendas");
        entity.HasKey(e => e.TiendaId);

        entity.Property(e => e.Sucursal)
              .IsRequired()
              .HasMaxLength(100);

        entity.Property(e => e.Direccion)
              .IsRequired()
              .HasMaxLength(200);
    });

    modelBuilder.Entity<Articulo>(entity =>
    {
        entity.ToTable("Articulos");
        entity.HasKey(e => e.ArticuloId);

        entity.Property(e => e.Codigo)
              .IsRequired()
              .HasMaxLength(50);

        entity.Property(e => e.Descripcion)
              .IsRequired()
              .HasMaxLength(500);

        entity.Property(e => e.Precio)
              .HasColumnType("decimal(18,2)");

        entity.Property(e => e.Imagen)
              .HasMaxLength(500);

        entity.HasIndex(e => e.Codigo).IsUnique();
    });

    modelBuilder.Entity<ArticuloTienda>(entity =>
    {
        entity.ToTable("ArticulosTiendas");
        entity.HasKey(e => e.ArticuloTiendaId);

        entity.Property(e => e.Fecha)
              .IsRequired();

        entity.HasOne(e => e.Articulo)
              .WithMany(a => a.ArticulosTiendas)
              .HasForeignKey(e => e.ArticuloId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Tienda)
              .WithMany(t => t.ArticulosTiendas)
              .HasForeignKey(e => e.TiendaId)
              .OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<ClienteArticulo>(entity =>
    {
        entity.ToTable("ClientesArticulos");
        entity.HasKey(e => e.ClienteArticuloId);

        entity.Property(e => e.Fecha)
              .IsRequired();

        entity.Property(e => e.Cantidad)
              .IsRequired();

        entity.HasOne(e => e.Cliente)
              .WithMany(c => c.ClienteArticulos)
              .HasForeignKey(e => e.ClienteId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.Articulo)
              .WithMany(a => a.ClienteArticulos)
              .HasForeignKey(e => e.ArticuloId)
              .OnDelete(DeleteBehavior.Cascade);
    });
}}