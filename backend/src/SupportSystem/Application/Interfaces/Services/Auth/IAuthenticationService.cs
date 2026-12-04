using SupportSystem.Application.DTOs.Identity;

namespace SupportSystem.Application.Interfaces.Services.Auth
{
    public interface IAuthenticationService
    {
        public Task<SessionReturnDTO> Login(LoginRequestDTO loginRequest);
        Task<SessionReturnDTO> RefreshSession(string jwtToken, string refreshToken);
    }
}
