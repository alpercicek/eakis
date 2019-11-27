using NHibernate;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EFlow.Core.Repository
{
    public class EFlowDBRepository<T> : IEFlowDBRepository<T> where T : class
    {
        private readonly ISession _session;
        private ITransaction _transaction;

        public EFlowDBRepository(ISession session)
        {
            _session = session;
        }
        public IQueryable<T> Query()
        {
            return _session.Query<T>();
        }

        public void BeginTransaction()
        {
            _transaction = _session.BeginTransaction();
        }

        public void CloseTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }

        public async Task Commit()
        {
            await _transaction.CommitAsync();
        }

        public async Task Delete(T entity)
        {
            _session.DeleteAsync(entity).Wait();
            await _session.FlushAsync();
        }

        public async Task Rollback()
        {
            await _transaction.RollbackAsync();
        }

        public async Task Save(T entity)
        {
            _session.SaveOrUpdateAsync(entity).Wait();
            await _session.FlushAsync();
        }
    }
}
