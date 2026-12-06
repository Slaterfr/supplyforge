using Microsoft.EntityFrameworkCore;
using SupplyForge.App.DTOs;
using SupplyForge.Database;
using SupplyForge.Domain.Entities.Tracking;
using SupplyForge.Infrastructure;
using SupplyForge.App.Interfaces;

namespace SupplyForge.App.Services
{
    public class TelemetryService : ITelemetryService
    {
        private readonly ApplicationDbContext _context;

        public TelemetryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<TelemetryDTO> GetLastlocation(Guid deviceId)
        {
            if (deviceId == Guid.Empty)
            {
                throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));
            }
            var locationData = await _context.Telemetries
                .Where(l => l.DeviceId == deviceId)
                .OrderByDescending(l => l.Timestamp)
                .FirstAsync();
            
            var location = new TelemetryDTO
            {
                Id = locationData.Id,
                Latitude = locationData.Latitude,
                Longitude = locationData.Longitude,
                DeviceId = locationData.DeviceId,
                Timestamp = locationData.Timestamp
            };
            return location;
        }
    }
}
