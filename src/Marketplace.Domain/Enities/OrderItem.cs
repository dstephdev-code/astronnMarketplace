namespace Marketplace.Domain.Enities
{
    public class OrderItem
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid OrderId { get; init; }
        public Guid ProductId { get; init; }
        public string ProductName { get; init; } = string.Empty;
        public decimal UnitPrice { get; init; }
        public int Quantity { get; init; }
    }
}