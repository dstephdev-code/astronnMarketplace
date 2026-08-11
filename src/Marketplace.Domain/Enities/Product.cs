namespace Marketplace.Domain.Enities
{
    public class Product
    {
        public Guid Id { get; init; } = Guid.CreateVersion7();
        public Guid WarehouseId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }

        public Dictionary<string, string> Attributes { get; set; } = [];

        public uint RowVersion { get; set; }
    }
}