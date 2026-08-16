using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync();

        Task<ProductDto?> GetByIdAsync(int id);

        Task<List<ProductDto>> SearchAsync(
            string? keyword,
            int? categoryId);

        Task<PagedResult<ProductDto>> GetPagedAsync(
            string? keyword,
            int? categoryId,
            string? sortBy,
            bool descending,
            int pageNumber,
            int pageSize);

        Task CreateAsync(ProductDto dto);

        Task<bool> UpdateAsync(ProductDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> SerialNumberExistsAsync(
            string? serialNumber,
            int? excludedId = null);
    }
}