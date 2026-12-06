using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class OrderDTO
    {
        [Required(ErrorMessage = "El ID del cliente es requerido.")]
        public Guid ClientId { get; set; }
    }
}

