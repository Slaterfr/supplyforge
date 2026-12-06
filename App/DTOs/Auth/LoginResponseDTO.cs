namespace SupplyForge.App.DTOs
{
    public class LoginResponseDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PreAuthToken { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<MembershipDTO> Memberships { get; set; } = new();
    }
}

