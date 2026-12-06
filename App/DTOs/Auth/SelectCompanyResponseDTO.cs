namespace SupplyForge.App.DTOs
{
    public class SelectCompanyResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public UserDTO? User { get; set; }
        public CompanyInfoDTO? Company { get; set; }
    }
}

