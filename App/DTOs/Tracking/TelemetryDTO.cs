using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class TelemetryDTO
    {
        public int Id { get; set; }
        public Guid DeviceId { get; set; }
        public DateTime Timestamp { get; set; }
        public string Latitude { get; set; } = "0.0";
        public string Longitude { get; set; } = "0.0";
    }

    public class CreateTelemetryDTO
    {
        [Required(ErrorMessage = "El ID del dispositivo es requerido.")]
        public Guid DeviceId { get; set; }

        public DateTime? Timestamp { get; set; }
        public string Latitude { get; set; } = "0.0";
        public string Longitude { get; set; } = "0.0";
    }
}

