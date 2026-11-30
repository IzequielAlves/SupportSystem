using SupportSystem.API.Application.DTOs.Identity;

namespace SupportSystem.API.Inftastructure.Persistence.Dapper.Identity
{
    public interface IAuthenticationRepository
    {
        public Task Auth(LoginRequestDTO loginRequest);
        public Task RefreshToken(RefreshSessionDTO refreshRequest);
    }
}
