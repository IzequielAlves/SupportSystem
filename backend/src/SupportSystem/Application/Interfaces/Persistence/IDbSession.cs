using Npgsql;

namespace SupportSystem.Application.Interfaces.Persistence
{
    public interface IDbSession
    {
        public NpgsqlConnection Connection { get; }
        public NpgsqlTransaction? Transaction { get; }
    }
}
