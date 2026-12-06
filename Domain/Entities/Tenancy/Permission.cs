namespace SupplyForge.Domain.Entities
{
    public sealed class Permission
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        public ICollection<MemberPermission> MemberPermissions { get; private set; } = new List<MemberPermission>();

        private Permission() { }

        public Permission(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Permission name cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Permission description cannot be null or empty.", nameof(description));
            }

            Name = name;
            Description = description;
        }

        public Permission(int id, string name, string description)
            : this(name, description)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Permission ID must be greater than zero.", nameof(id));
            }

            Id = id;
        }
    }
}

