using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class ShipmentItemDTO
    {
        [Required(ErrorMessage = "El ID del producto es requerido.")]
        public Guid ProductId { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser un entero positivo.")]
        public int UnitQuantity { get; set; }

        [Required(ErrorMessage = "El peso unitario es requerido.")]
        [Range(0, double.MaxValue, ErrorMessage = "El peso unitario no puede ser negativo.")]
        public decimal UnitWeight { get; set; }

        [Required(ErrorMessage = "El precio unitario es requerido.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio unitario no puede ser negativo.")]
        public decimal UnitPrice { get; set; }
    }
}

