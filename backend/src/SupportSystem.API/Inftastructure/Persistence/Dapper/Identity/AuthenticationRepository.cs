using Dapper;
using SupportSystem.API.Application.DTOs.Identity;
using SupportSystem.API.Application.Services.Auth;
using SupportSystem.API.Domain.Entities.Identity;
using SupportSystem.API.Domain.Exceptions;
using SupportSystem.API.Inftastructure.Security;

namespace SupportSystem.API.Inftastructure.Persistence.Dapper.Identity
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        private readonly IDbConnectionFactory _dbFactory;
        private readonly IPasswordHasher _passwordHasher;
        public AuthenticationRepository(IDbConnectionFactory dbFactory, IPasswordHasher passwordHasher) 
        { 
            _dbFactory = dbFactory;
            _passwordHasher = passwordHasher;
        } 
        
        public async Task<LoginReturnDTO> Auth(LoginRequestDTO loginRequest)
        {
            var connection = _dbFactory.CreateConnection();
            await connection.OpenAsync();

            const string query = 
                @"SELECT id, username, password, role 
                FROM identity.user 
                WHERE active = true AND username = @Username
                LIMIT 1";

            var user = await connection.QueryFirstAsync<User>(query, new { loginRequest.Username });

            if (user == null) throw new NotFoundException("User");

            bool isPasswordCorrect = _passwordHasher.Verify(loginRequest.Password, user.Password);

            if (!isPasswordCorrect) throw new IncorrectPasswordException();

            var token = TokenService.GenerateToken(user);

            return new()
            {
                Token = token,
                RefreshToken = "",
                DisplayName = user.DisplayName,
                UserPfpColor = user.PfpColor,
            };
        }

        public async Task RefreshToken(RefreshSessionDTO refreshRequest)
        {

        }

        private async Task GetClaims(Guid UserId)
        {

        }
    }
}
