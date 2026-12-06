using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class ClientDTO
    {
        [Required(ErrorMessage = "El nombre del cliente es requerido.")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ubicación es requerida.")]
        [StringLength(250, ErrorMessage = "La ubicación no puede exceder 250 caracteres.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "La información de contacto es requerida.")]
        [StringLength(200, ErrorMessage = "El contacto no puede exceder 200 caracteres.")]
        public string ContactInfo { get; set; } = string.Empty;
    }
}

