using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Domain;

namespace Warehouse.Api.Data;

public sealed class WarehouseDb(DbContextOptions<WarehouseDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Movement> Movements => Set<Movement>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        model.Entity<Product>().Property(p => p.Name).HasMaxLength(200);
        model.Entity<Product>().Property(p => p.Sku).HasMaxLength(80);
        model.Entity<Product>().Property(p => p.Version).IsConcurrencyToken();
        model.Entity<Movement>().HasOne<Product>().WithMany().HasForeignKey(m => m.ProductId);
    }
}
