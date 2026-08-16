using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Interfaces.Repositories
{
    public interface IProductRepository
        : IGenericRepository<Product>
    {
        Task<List<Product>> GetAllWithDetailsAsync();

        Task<Product?> GetByIdWithDetailsAsync(int id);

        Task<List<Product>> SearchWithDetailsAsync(
            string? keyword,
            int? categoryId);

        Task<(List<Product> Items, int TotalCount)>
            GetPagedWithDetailsAsync(
                string? keyword,
                int? categoryId,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize);
    }
}
