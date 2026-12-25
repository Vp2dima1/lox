using Warehouse.Api.Data;
using Warehouse.Api.Domain;

namespace Warehouse.Api.Services;

public sealed class WarehouseService(IProductRepository repository,
    IMovementStrategyFactory factory, MovementNotifier notifier)
{
    public async Task<Product> Create(CreateProduct request, CancellationToken ct)
    {
        var name = request.Name?.Trim() ?? "";
        var sku = request.Sku?.Trim().ToUpperInvariant() ?? "";
        if (name.Length is < 1 or > 200 || sku.Length is < 1 or > 80)
            throw new ArgumentException("Название: 1–200 символов, артикул: 1–80 символов");
        if (await repository.SkuExists(sku, ct))
            throw new InvalidOperationException("Артикул уже существует");
        var product = new Product { Name = name, Sku = sku };
        repository.Add(product);
        await repository.Save(ct);
        return product;
    }

    public async Task<Movement?> Move(Guid id, MoveRequest request, CancellationToken ct)
    {
        if (request.Quantity <= 0 || !Enum.IsDefined(request.Kind))
            throw new ArgumentException("Укажите положительное количество и корректный тип операции");
        var product = await repository.Find(id, ct);
        if (product is null) return null;
        product.Quantity = factory.Create(request.Kind).Apply(product.Quantity, request.Quantity);
        product.Version = Guid.NewGuid();
        var movement = new Movement { ProductId = id, Kind = request.Kind, Quantity = request.Quantity };
        repository.AddMovement(movement);
        await repository.Save(ct);
        notifier.Notify(movement);
        return movement;
    }
}
