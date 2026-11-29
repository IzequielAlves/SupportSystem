using Npgsql;

namespace SupportSystem.API.Inftastructure.Persistence.Dapper
{
    public interface IDbConnectionFactory
    {
        public NpgsqlConnection CreateConnection();
    }
}
