using Npgsql;
using SupportSystem.Application.Interfaces.Persistence;

namespace SupportSystem.Inftastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork, IDbSession
    {
        private readonly IDbConnectionFactory _dbFactory;
        public NpgsqlConnection Connection { get; private set; }
        public NpgsqlTransaction? Transaction { get; private set; }
        public UnitOfWork(IDbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task BeginTransactionAsync()
        {
            Connection = _dbFactory.CreateConnection();
            await Connection.OpenAsync();

            Transaction = await Connection.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (Transaction == null)
                throw new InvalidOperationException("Unable to commit transaction");

            await Transaction.CommitAsync();
        }

        public async Task RollbackTransactionAsync()
        {
            if (Transaction == null)
                return;

                await Transaction.RollbackAsync();
        }

        public async ValueTask DisposeAsync() 
        {
            if (Transaction != null)
                await Transaction.DisposeAsync();

            if (Connection != null)
                await Connection.DisposeAsync();
        }
    }
}
