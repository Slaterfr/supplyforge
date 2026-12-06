using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyForge.Domain.Entities.Tracking;

namespace SupplyForge.Infrastructure.Configurations
{
    public sealed class TelemetryConfig : IEntityTypeConfiguration<Telemetry>
    {
        public void Configure(EntityTypeBuilder<Telemetry> builder)
        {
            builder.ToTable("Telemetries");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id)
                .ValueGeneratedOnAdd();

            builder.Property(t => t.DeviceId)
                .IsRequired();

            builder.Property(t => t.Timestamp)
                .IsRequired();

            // Relationship: Device -> Telemetries (One-to-Many)
            builder.HasOne(t => t.Device)
                .WithMany(d => d.Telemetries)
                .HasForeignKey(t => t.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

