namespace SupplyForge.Domain.Entities.Tracking
{
    public sealed class Telemetry
    {
        public int Id { get; private set; }
        public Guid DeviceId { get; private set; }
        public DateTime Timestamp { get; private set; }

        public Device Device { get; private set; } = null!;
        public string Latitude { get; private set; } = "0.0";
        public string Longitude { get; private set; } = "0.0";

        private Telemetry() { }

        public Telemetry(Guid deviceId, DateTime? timestamp = null, string latitude = "0.0", string longitude = "0.0")
        {
            if (deviceId == Guid.Empty)
            {
                throw new ArgumentException("Device ID cannot be empty.", nameof(deviceId));
            }

            DeviceId = deviceId;
            Timestamp = timestamp ?? DateTime.UtcNow;
            Latitude = latitude;
            Longitude = longitude;
        }
    }
}
