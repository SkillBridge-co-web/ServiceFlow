using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetAllAsync();

        Task<CategoryDto?> GetByIdAsync(int id);

        Task<List<CategoryDto>> SearchAsync(string? keyword);

        Task<bool> NameExistsAsync(string name, int? excludedId = null);
        Task<PagedResult<CategoryDto>> GetPagedAsync(
    string? keyword,
    string? sortBy,
    bool descending,
    int pageNumber,
    int pageSize);
        Task CreateAsync(CategoryDto dto);

        Task<bool> UpdateAsync(CategoryDto dto);

        Task<bool> DeleteAsync(int id);
    }
}