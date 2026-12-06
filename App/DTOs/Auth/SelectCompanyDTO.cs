using System.ComponentModel.DataAnnotations;

namespace SupplyForge.App.DTOs
{
    public class SelectCompanyDTO
    {
        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "El email no es válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ID de compañía es requerido.")]
        public Guid CompanyId { get; set; }
    }
}

