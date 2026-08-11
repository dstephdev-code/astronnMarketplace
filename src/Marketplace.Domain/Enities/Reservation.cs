namespace Marketplace.Domain.Enities
{
    public class Reservation
    {
        private static readonly double _expirationOffsetMinutes = 30;
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid OrderId { get; init; }
        public Guid ProductId { get; init; }
        public int Quantity { get; private set; }
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ExpiresAt { get; private set; } = DateTimeOffset.UtcNow.AddMinutes(_expirationOffsetMinutes);
    }
}
