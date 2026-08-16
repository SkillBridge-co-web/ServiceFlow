using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface ICustomerRepository
        : IGenericRepository<Customer>
    {
        Task<(List<Customer> Items, int TotalCount)>
            GetPagedAsync(
                string? keyword,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize);
    }
}
