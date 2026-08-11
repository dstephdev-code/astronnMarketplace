namespace Marketplace.Domain.Enities
{
    public class Order
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid CustomerId { get; init; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; private set; } = OrderStatus.Cart;
        public decimal TotalSum { get; private set; }

        public List<OrderItem> Items { get; private set; } = [];
    }
    public enum OrderStatus
    {
        Cart = 1,
        Paid = 2,
        Expired = 3
    }
}