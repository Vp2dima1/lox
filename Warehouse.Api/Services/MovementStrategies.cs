using Warehouse.Api.Domain;

namespace Warehouse.Api.Services;

// Strategy
public interface IMovementStrategy
{
    int Apply(int current, int quantity);
}

public sealed class ReceiptStrategy : IMovementStrategy
{
    public int Apply(int current, int quantity) => checked(current + quantity);
}

public sealed class ShipmentStrategy : IMovementStrategy
{
    public int Apply(int current, int quantity) =>
        quantity <= current ? current - quantity : throw new InvalidOperationException("Недостаточно товара");
}

// Factory
public interface IMovementStrategyFactory
{
    IMovementStrategy Create(MovementKind kind);
}

public sealed class MovementStrategyFactory : IMovementStrategyFactory
{
    public IMovementStrategy Create(MovementKind kind) => kind switch
    {
        MovementKind.Receipt => new ReceiptStrategy(),
        MovementKind.Shipment => new ShipmentStrategy(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
