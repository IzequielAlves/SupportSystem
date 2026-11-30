namespace SupportSystem.API.Application.DTOs.Identity
{
    public class RefreshSessionDTO
    {
        public string JwtToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
