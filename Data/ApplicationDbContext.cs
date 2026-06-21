using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionDespacho.Models;

namespace GestionDespacho.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallePedidos => Set<DetallePedido>();
    public DbSet<CarritoItem> CarritoItems => Set<CarritoItem>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Índice único en Codigo de Producto: no pueden existir dos productos
        // con el mismo código. Esto se verifica a nivel de base de datos.
        builder.Entity<Producto>()
            .HasIndex(p => p.Codigo)
            .IsUnique();

        // Subtotal se calcula en la aplicación antes de guardar

        // Seed data: datos iniciales para poder probar el sistema sin tener
        // que cargar clientes y productos desde cero cada vez.
        builder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Cliente Demo", Email = "demo@example.com", Telefono = "123456789" }
        );

        builder.Entity<Producto>().HasData(
            new Producto { Id = 1, Codigo = "PROD001", Descripcion = "Producto de ejemplo 1", PrecioUnitario = 100m, Stock = 50 },
            new Producto { Id = 2, Codigo = "PROD002", Descripcion = "Producto de ejemplo 2", PrecioUnitario = 250.50m, Stock = 30 },
            new Producto { Id = 3, Codigo = "PROD003", Descripcion = "Producto de ejemplo 3", PrecioUnitario = 49.99m, Stock = 100 }
        );
    }
}
