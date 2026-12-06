using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class DeviceDTO
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastSeen { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateDeviceDTO
    {
        [Required(ErrorMessage = "El nombre del dispositivo es requerido.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
        public string? Description { get; set; }
    }

    public class UpdateDeviceDTO
    {
        [Required(ErrorMessage = "El nombre del dispositivo es requerido.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 150 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}

