using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class VehicleDTO
    {
        [Required(ErrorMessage = "La placa del vehículo es requerida.")]
        [StringLength(20, ErrorMessage = "La placa no puede exceder 20 caracteres.")]
        public string PlateNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "La capacidad máxima de carga es requerida.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "La capacidad máxima debe ser mayor a cero.")]
        public decimal MaxLoad { get; set; }
    }
}

