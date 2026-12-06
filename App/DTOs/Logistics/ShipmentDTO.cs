using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class ShipmentDTO
    {
        [Required(ErrorMessage = "El origen es requerido.")]
        public string Origin { get; set; } = string.Empty;

        [Required(ErrorMessage = "El destino es requerido.")]
        public string Destination { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de envío es requerida.")]
        public DateTime ShipmentDate { get; set; }

        public List<ShipmentItemDTO> Items { get; set; } = new();
    }
}

