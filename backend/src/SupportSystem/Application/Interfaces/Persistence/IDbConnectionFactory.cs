using Npgsql;

namespace SupportSystem.Application.Interfaces.Persistence
{
    public interface IDbConnectionFactory
    {
        public NpgsqlConnection CreateConnection();
    }
}
