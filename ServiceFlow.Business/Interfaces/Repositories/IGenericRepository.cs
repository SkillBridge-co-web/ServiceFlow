using ServiceFlow.Domain.Common;
using System.Linq.Expressions;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface IGenericRepository<T>
        where T : BaseEntity
    {
        Task<List<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task<List<T>> FindAsync(
            Expression<Func<T, bool>> condition);

        Task<bool> ExistsAsync(
            Expression<Func<T, bool>> condition);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        Task<(List<T> Items, int TotalCount)>
            GetPagedAsync(
                int pageNumber,
                int pageSize,
                Expression<Func<T, bool>>? condition = null);
    }
}
