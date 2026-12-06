using SupplyForge.App.Interfaces;

namespace SupplyForge.Domain.Entities.Tracking
{
    public sealed class Device : ITenantInterface
    {
        public Guid Id { get; private set; }
        public Guid CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string? Description { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastSeen { get; private set; }
        public bool IsActive { get; private set; }

        public Company Company { get; private set; } = null!;
        public ICollection<Telemetry> Telemetries { get; private set; } = new List<Telemetry>();

        private Device() { } 

        public Device(Guid companyId, string name, string? description = null)
        {
            if (companyId == Guid.Empty)
            {
                throw new ArgumentException("Company ID cannot be empty.", nameof(companyId));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Device name cannot be null or empty.", nameof(name));
            }

            Id = Guid.NewGuid();
            CompanyId = companyId;
            Name = name;
            Description = description;
            CreatedAt = DateTime.UtcNow;
            LastSeen = DateTime.UtcNow;
            IsActive = true;
        }
    }
}
