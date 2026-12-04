using SupportSystem.Application.DTOs.Identity;

namespace SupportSystem.Application.Interfaces.Services.Auth
{
    public interface IAuthenticationService
    {
        public Task<LoginReturnDTO> Login(LoginRequestDTO loginRequest);
    }
}
