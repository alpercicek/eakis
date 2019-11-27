using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EFlow.Core.Repository
{
    public interface IEFlowDBRepository<T> where T : class
    {
        void BeginTransaction();
        Task Commit();
        Task Rollback();
        void CloseTransaction();
        Task Save(T entity);
        Task Delete(T entity);
        IQueryable<T> Query();
    }

}
