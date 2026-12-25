namespace Warehouse.Api.Domain;

public enum MovementKind { Receipt, Shipment }

public sealed class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
}

public sealed class Movement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProductId { get; set; }
    public MovementKind Kind { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record CreateProduct(string Name, string Sku);
public record MoveRequest(MovementKind Kind, int Quantity);
