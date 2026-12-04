using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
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

        public async Task RotateRefreshTokenAsync(Guid userId, string newRefreshToken)
        {
            if (_dbSession.Transaction == null)
                throw new InvalidOperationException("Transaction is not open");

            const string query = @"UPDATE identity.refresh_token SET refresh_token = @NewRefreshToken WHERE user_id = @UserId";

            int rowsAffected = await _dbSession.Connection.ExecuteAsync(query, new { NewRefreshToken = newRefreshToken, UserId = userId });

            if (rowsAffected != 1)
                throw new Exception("Insert error");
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
            int rowsAffected = await _dbSession.Connection.ExecuteAsync(query,
                new
                {
                    UserId = userId,
                    RefreshToken = refreshToken,
                    ExpiresAt = maxAge
                }, 
                _dbSession.Transaction);

            if (rowsAffected != 1)
                throw new Exception("Insert error");
        }
    }
}
