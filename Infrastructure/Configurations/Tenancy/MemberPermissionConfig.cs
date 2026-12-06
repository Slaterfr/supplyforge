using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyForge.Domain.Entities;

namespace SupplyForge.Infrastructure.Configurations
{
    public sealed class MemberPermissionConfig : IEntityTypeConfiguration<MemberPermission>
    {
        public void Configure(EntityTypeBuilder<MemberPermission> builder)
        {
            builder.ToTable("MemberPermissions");

            // Composite Primary Key
            builder.HasKey(mp => new { mp.RoleId, mp.CompanyId, mp.PermissionId });

            // Relationship: Role -> MemberPermission (One-to-Many)
            builder.HasOne(mp => mp.Role)
                .WithMany(r => r.Permissions)
                .HasForeignKey(mp => mp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Company -> MemberPermission (One-to-Many)
            builder.HasOne(mp => mp.Company)
                .WithMany()
                .HasForeignKey(mp => mp.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Permission -> MemberPermission (One-to-Many)
            builder.HasOne(mp => mp.Permission)
                .WithMany(p => p.MemberPermissions)
                .HasForeignKey(mp => mp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

