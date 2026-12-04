using SupportSystem.Domain.Entities.Identity;

namespace SupportSystem.Application.Interfaces.Persistence.Identity
{
    public interface IUsersRepository
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByIdAsync(Guid userId);
    }
}
