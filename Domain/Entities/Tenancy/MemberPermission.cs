namespace SupplyForge.Domain.Entities
{
    public sealed class MemberPermission
    {
        public int RoleId { get; private set; }
        public Guid CompanyId { get; private set; }
        public int PermissionId { get; private set; }

        public Role Role { get; private set; } = null!;
        public Company Company { get; private set; } = null!;
        public Permission Permission { get; private set; } = null!;

        private MemberPermission() { }

        public MemberPermission(int roleId, Guid companyId, int permissionId)
        {
            if (roleId <= 0)
            {
                throw new ArgumentException("Role ID must be greater than zero.", nameof(roleId));
            }

            if (companyId == Guid.Empty)
            {
                throw new ArgumentException("Company ID cannot be empty.", nameof(companyId));
            }

            if (permissionId <= 0)
            {
                throw new ArgumentException("Permission ID must be greater than zero.", nameof(permissionId));
            }

            RoleId = roleId;
            CompanyId = companyId;
            PermissionId = permissionId;
        }
    }
}

