namespace Marketplace.Domain.Enities
{
    public class Cart
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid CustomerId { get; init; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; private set; } = DateTimeOffset.UtcNow;
        public IReadOnlyCollection<CartItem> Items => _items;
        private readonly List<CartItem> _items = [];
        public decimal TotalSum { get; private set; }
    }
}