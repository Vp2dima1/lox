using Warehouse.Api.Domain;

namespace Warehouse.Api.Services;

// Observer
public interface IMovementObserver
{
    void OnMovement(Movement movement);
}

public sealed class LoggingMovementObserver(ILogger<LoggingMovementObserver> logger) : IMovementObserver
{
    public void OnMovement(Movement movement) =>
        logger.LogInformation("Movement {Id}: {Kind}, product {ProductId}, quantity {Quantity}",
            movement.Id, movement.Kind, movement.ProductId, movement.Quantity);
}

public sealed class MovementNotifier(IEnumerable<IMovementObserver> observers)
{
    public void Notify(Movement movement)
    {
        foreach (var observer in observers)
        {
            try { observer.OnMovement(movement); }
            catch (Exception ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); }
        }
    }
}
