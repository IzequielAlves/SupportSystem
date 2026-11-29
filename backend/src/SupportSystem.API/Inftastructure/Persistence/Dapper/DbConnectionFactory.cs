using Npgsql;

namespace SupportSystem.API.Inftastructure.Persistence.Dapper
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        public NpgsqlConnection CreateConnection()
        {
            var dbName = Environment.GetEnvironmentVariable("DB_NAME");
            var pswd = Environment.GetEnvironmentVariable("DB_PASSWORD");
            var user = Environment.GetEnvironmentVariable("DB_USER");

            var connectionString =
                $"Host=127.0.0.1:5432;" +
                $"Database={dbName};" +
                $"Username={user};" +
                $"Password={pswd}";

            return new NpgsqlConnection(connectionString);
        }
    }
}
