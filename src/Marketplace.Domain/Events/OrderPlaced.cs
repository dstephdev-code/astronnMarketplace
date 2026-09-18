namespace Marketplace.Domain.Events
{
    public sealed record OrderPlaced(
        Guid OrderId,
        Guid CustomerId);
}
