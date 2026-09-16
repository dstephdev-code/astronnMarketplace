namespace Marketplace.Domain.Enities
{
    public class Customer
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
    }
}
