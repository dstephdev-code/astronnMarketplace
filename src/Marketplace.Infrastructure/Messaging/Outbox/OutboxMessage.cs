namespace Marketplace.Infrastructure.Messaging.Outbox
{
    public class OutboxMessage
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public string Type { get; init; } = string.Empty;
        public string Payload { get; init; } = string.Empty;
        public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? ProcessedAt { get; private set; }
        public string? Error { get; private set; }
    }
}