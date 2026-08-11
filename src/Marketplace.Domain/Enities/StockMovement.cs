namespace Marketplace.Domain.Enities
{
    public class StockMovement
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid ProductId { get; init; }
        public int Quantity { get; init; }
        public MovementType Type { get; init; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    }

    public enum MovementType
    {
        Receipt = 1,
        Shipment = 2
    }
}