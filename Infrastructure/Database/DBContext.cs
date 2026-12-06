using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using SupplyForge.Database;
using SupplyForge.Domain.Entities;
using SupplyForge.Domain.Entities.Tracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyForge.Infrastructure.Configurations;
using SupplyForge.App.Interfaces;

namespace SupplyForge.Database
{
    public class ApplicationDbContext : DbContext
    {
        private readonly ICurrentUser _currentUser;
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUser currentUser)
            : base(options)
        {
            _currentUser = currentUser;
        }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // Apply query filter to Product entities
            modelBuilder.Entity<Product>().HasQueryFilter(p => p.CompanyId == _currentUser.CompanyId);


            modelBuilder.Entity<Order>().HasQueryFilter(o => o.ClientId == _currentUser.CompanyId);
        }


        public DbSet<Product> Products { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentItem> ShipmentItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyMember> CompanyMembers { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<MemberPermission> MemberPermissions { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Telemetry> Telemetries { get; set; }

    }
}