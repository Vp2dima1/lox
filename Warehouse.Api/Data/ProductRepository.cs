using Microsoft.EntityFrameworkCore;
using Warehouse.Api.Domain;

namespace Warehouse.Api.Data;

public interface IProductRepository
{
    Task<List<Product>> List(CancellationToken ct);
    Task<Product?> Find(Guid id, CancellationToken ct);
    Task<bool> SkuExists(string sku, CancellationToken ct);
    void Add(Product product);
    void AddMovement(Movement movement);
    Task<List<Movement>> History(Guid id, CancellationToken ct);
    Task Save(CancellationToken ct);
}

public sealed class ProductRepository(WarehouseDb db) : IProductRepository
{
    public Task<List<Product>> List(CancellationToken ct) =>
        db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct);
    public Task<Product?> Find(Guid id, CancellationToken ct) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
    public Task<bool> SkuExists(string sku, CancellationToken ct) =>
        db.Products.AnyAsync(p => p.Sku == sku, ct);
    public void Add(Product product) => db.Products.Add(product);
    public void AddMovement(Movement movement) => db.Movements.Add(movement);
    public Task<List<Movement>> History(Guid id, CancellationToken ct) =>
        db.Movements.AsNoTracking().Where(m => m.ProductId == id)
          .OrderByDescending(m => m.CreatedAt).ToListAsync(ct);
    public async Task Save(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
