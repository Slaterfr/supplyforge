using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class ProductDTO
    {
        [Required(ErrorMessage = "El nombre del producto es requerido.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "El precio es requerido.")]
        [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "El peso es requerido.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El peso debe ser mayor a cero.")]
        public decimal Weight { get; set; }
    }
}

