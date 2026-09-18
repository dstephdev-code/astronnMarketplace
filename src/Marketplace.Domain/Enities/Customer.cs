namespace Marketplace.Domain.Enities
{
    public class Customer
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public string Username { get; private set; } = string.Empty;

        public static Customer Create(string username)
        {
            return new Customer { Username = username };
        }
    }
}
