using Dapper;
using SupportSystem.Application.Interfaces.Persistence;
using SupportSystem.Application.Interfaces.Persistence.Identity;
using SupportSystem.Domain.Entities.Identity;
using SupportSystem.Domain.Exceptions;

namespace SupportSystem.Inftastructure.Persistence.Dapper.Identity
{
    public class UsersRepository : IUsersRepository
    {
        private readonly IDbSession _dbSession;
        public UsersRepository(IDbSession dbSession)
        {
            _dbSession = dbSession;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("username can't be null");

            const string query = @"SELECT * FROM identity.user WHERE username = @Username";

            var user = await _dbSession.Connection.QueryFirstOrDefaultAsync<User>(query, new { Username = username });

            if (user == null)
                throw new NotFoundException("user");

            return user;
        }

        public async Task GetUsersPaged(int page, bool active)
        {

        }
    }
}
