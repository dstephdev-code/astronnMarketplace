namespace Marketplace.Domain.Enities
{
    public class OutboxMessage
    {
        public Guid Id { get; init; }
        public MessageType Typt { get; private set; }
        public string Payload { get; private set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ProcessedAt { get; private set; }
    }

    public enum MessageType{
        OrderCreated,
        StockUpdated
    }
}