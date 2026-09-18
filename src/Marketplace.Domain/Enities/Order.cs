namespace Marketplace.Domain.Enities
{
    public class Order
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid CustomerId { get; init; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public IReadOnlyCollection<OrderItem> Items => _items;
        private readonly List<OrderItem> _items = [];
        public decimal TotalSum { get; init; }
    }
}