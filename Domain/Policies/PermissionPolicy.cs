using Microsoft.AspNetCore.Authorization;

namespace SupplyForge.Domain.Policies
{
    public class PermissionPolicy(string permission) : IAuthorizationRequirement
    {
        public string Permission { get; } = permission;
    }
}
