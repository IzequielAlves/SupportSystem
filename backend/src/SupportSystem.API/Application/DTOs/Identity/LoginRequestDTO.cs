namespace SupportSystem.API.Application.DTOs.Identity
{
    public class LoginRequestDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginReturnDTO
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string UserPfpColor { get; set; } = string.Empty;
    }
}
