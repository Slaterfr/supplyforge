using SupplyForge.App.Interfaces;

namespace SupplyForge.Domain.Entities
{
    public sealed class Product : ITenantInterface
    {
        public Guid Id { get; private set; }
        public Guid CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public decimal Weight { get; private set; }

        private Product()
        {
            // For EF Core
        }

        public Product(string name, Guid companyId, string description, decimal price, decimal weight)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Product description cannot be null or empty.", nameof(description));
            }

            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Product price cannot be negative.");
            }

            if (weight < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Product weight cannot be zero or negative.");
            }

            Id = Guid.NewGuid();
            Name = name;
            CompanyId = companyId;
            Description = description;
            Price = price;
            Weight = weight;
        }
    }
}

