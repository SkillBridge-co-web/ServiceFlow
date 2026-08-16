using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Business.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllAsync();

        Task<CustomerDto?> GetByIdAsync(int id);

        Task<List<CustomerDto>> SearchAsync(string? keyword);
        Task<PagedResult<CustomerDto>> GetPagedAsync(
      string? keyword,
      string? sortBy,
      bool descending,
      int pageNumber,
      int pageSize);
        Task<CustomerDto> CreateAsync(CustomerDto dto);

        Task<bool> UpdateAsync(CustomerDto dto);

        Task<bool> DeleteAsync(int id);
    }
}