namespace Marketplace.Domain.Enities
{
    public class OrderItem
    {
        public Guid Id { get; init; }
        public Guid OrderId { get; init; }
        public Guid ProductId { get; init; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; init; }

        public Order? Order { get; set; }
    }
}