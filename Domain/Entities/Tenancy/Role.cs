namespace SupplyForge.Domain.Entities
{
    public sealed class Role
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        public ICollection<CompanyMember> Members { get; private set; } = new List<CompanyMember>();
        public ICollection<MemberPermission> Permissions { get; private set; } = new List<MemberPermission>();

        private Role() { }

        public Role(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Role name cannot be null or empty.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Role description cannot be null or empty.", nameof(description));
            }

            Name = name;
            Description = description;
        }

        public Role(int id, string name, string description)
            : this(name, description)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Role ID must be greater than zero.", nameof(id));
            }

            Id = id;
        }
    }
}

