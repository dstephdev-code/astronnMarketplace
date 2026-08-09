namespace Marketplace.Domain.Enities
{
    public class Order
    {
        public Guid Id { get; init; }
        public Guid CustomerId { get; init; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; private set; } = OrderStatus.Pending;
        public decimal TotalSum { get; private set; }

        public List<OrderItem> Items { get; private set; } = [];
    }
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Cancelled
    }
}