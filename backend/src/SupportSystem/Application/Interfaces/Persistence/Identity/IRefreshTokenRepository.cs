namespace SupportSystem.Application.Interfaces.Persistence.Identity
{
    public interface IRefreshTokenRepository
    {
        Task RemoveRefreshTokenAsync(Guid userId);
        Task InsertRefreshTokenAsync(Guid userId, string refreshToken);
        Task<string> GetRefreshTokenAsync(Guid userId);
        Task RotateRefreshTokenAsync(Guid userId, string newRefreshToken);
    }
}
