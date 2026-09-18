namespace Marketplace.Domain.Enities
{
    public class Product
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public string Name { get; private set; } = string.Empty;
        public decimal Price { get; private set; }

        // Вместо string description, createion date, material, etc... Чтобы в БД можно было индексировать более оптимизированно.
        public Dictionary<string, string> Attributes { get; set; } = [];
        public int AvailableQuantity { get; private set; }

        // Soft delete для аналитики, может быть потом придумаю что-то для hard delete
        public DateTimeOffset? DeletedAt { get; private set; }
    }
}