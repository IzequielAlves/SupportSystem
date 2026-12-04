using Dapper;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using SupportSystem.Application.DTOs.Identity;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Persistence.Identity;
using SupportSystem.Application.Services.Auth;
using SupportSystem.Domain.Entities.Identity;
using SupportSystem.Domain.Exceptions;
using SupportSystem.Inftastructure.Security;
using System.Security.Claims;

namespace SupportSystem.Inftastructure.Persistence.Dapper.Identity
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly int _maxRefreshAgeHours = 24;
        private readonly IDbSession _dbSession;
        public RefreshTokenRepository(IDbSession dbSession) => _dbSession = dbSession;
       
        private async Task<LoginReturnDTO> RefreshSession(RefreshSessionDTO refreshRequest)
        {
            var principal = TokenService.GetPrincipalFromToken(refreshRequest.JwtToken);
            var userIdString = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? throw new SecurityTokenException("Invalid access token");

            var userId = Guid.Parse(userIdString);

            var savedRefreshToken = await GetRefreshTokenAsync(userId);

            if (savedRefreshToken != refreshRequest.RefreshToken)
                throw new SecurityTokenException("Invalid refresh token.");

            await RemoveRefreshTokenAsync(userId);
            var newJwtToken = TokenService.GenerateToken(principal.Claims);
            var newRefreshToken = TokenService.GenerateRefreshToken();

            await InsertRefreshTokenAsync(userId, newRefreshToken);

            return new()
            {
                Token = newJwtToken,
                RefreshToken = newRefreshToken,
            };
        }

        public async Task RemoveRefreshTokenAsync(Guid userId)
        {
            if (_dbSession.Transaction == null)
                throw new InvalidOperationException("Transaction is not open");

            const string query = @"DELETE FROM identity.refresh_token WHERE user_id = @UserId";

            await _dbSession.Connection.QueryAsync(query, new { UserId = userId }, _dbSession.Transaction);
        }

        public async Task<string> GetRefreshTokenAsync(Guid userId)
        {
            if (_dbSession.Transaction == null)
                throw new InvalidOperationException("Transaction is not open");

            const string query = @"SELECT refresh_token FROM identity.refresh_token WHERE user_id = @UserId AND expires_at > NOW() FOR UPDATE";

            string refreshToken = await _dbSession.Connection.QueryFirstOrDefaultAsync<string>(query, new { UserId = userId }, _dbSession.Transaction)
                ?? throw new NotFoundException("Valid refresh token");

            return refreshToken;
        }
        
        public async Task InsertRefreshTokenAsync(Guid userId, string refreshToken)
        {
            const string query = 
                @"INSERT INTO identity.refresh_token (user_id, refresh_token, expires_at) 
                VALUES (@UserId, @RefreshToken, @ExpiresAt)";

            if (_dbSession.Transaction == null)
                throw new InvalidOperationException("Transaction is not open");

            var maxAge = DateTime.Now.AddHours(_maxRefreshAgeHours);
            int results = await _dbSession.Connection.ExecuteAsync(query,
                new
                {
                    UserId = userId,
                    RefreshToken = refreshToken,
                    ExpiresAt = maxAge
                }, 
                _dbSession.Transaction);

            if (results != 1)
                throw new Exception("Insert error");
        }
    }
}
