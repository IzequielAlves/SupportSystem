namespace SupportSystem.Application.Interfaces.Persistence.Identity
{
    public interface IRefreshTokenRepository
    {
        public Task RemoveRefreshTokenAsync(Guid userId);
        Task InsertRefreshTokenAsync(Guid userId, string refreshToken);
    }
}
