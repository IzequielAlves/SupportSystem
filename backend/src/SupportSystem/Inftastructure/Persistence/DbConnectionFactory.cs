using Npgsql;
using SupportSystem.Application.Interfaces.Persistence;

namespace SupportSystem.Inftastructure.Persistence
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        public NpgsqlConnection CreateConnection()
        {
            var dbName = Environment.GetEnvironmentVariable("DB_NAME");
            var pswd = Environment.GetEnvironmentVariable("DB_PASSWORD");
            var user = Environment.GetEnvironmentVariable("DB_USER");

            var connectionString =
                $"Host=host.docker.internal;" +
                $"Database={dbName};" +
                $"Username={user};" +
                $"Password={pswd}";

            return new NpgsqlConnection(connectionString);
        }
    }
}
