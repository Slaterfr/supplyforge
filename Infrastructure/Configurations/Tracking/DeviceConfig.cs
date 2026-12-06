using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyForge.Domain.Entities.Tracking;

namespace SupplyForge.Infrastructure.Configurations
{
    public sealed class DeviceConfig : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.ToTable("Devices");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.CompanyId)
                .IsRequired();

            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(d => d.Description)
                .HasMaxLength(500);

            builder.Property(d => d.CreatedAt)
                .IsRequired();

            builder.Property(d => d.LastSeen)
                .IsRequired();

            builder.Property(d => d.IsActive)
                .IsRequired();

            // Relationship: Company -> Devices (One-to-Many)
            builder.HasOne(d => d.Company)
                .WithMany()
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relationship: Device -> Telemetries (One-to-Many)
            builder.HasMany(d => d.Telemetries)
                .WithOne(t => t.Device)
                .HasForeignKey(t => t.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

