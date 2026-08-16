using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface ICategoryRepository
        : IGenericRepository<Category>
    {
        Task<(List<Category> Items, int TotalCount)>
            GetPagedAsync(
                string? keyword,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize);
    }
}
