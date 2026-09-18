namespace Marketplace.Domain.Enities
{
    public class CartItem
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid CartId { get; init; }
        public Guid ProductId { get; init; }
        public int Quantity { get; private set; }
    }
}