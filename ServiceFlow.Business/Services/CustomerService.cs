using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Mappings;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            List<Customer> customers =
                await _unitOfWork.Customers.GetAllAsync();

            return customers
                .OrderBy(customer => customer.Name)
                .Select(customer => customer.ToDto())
                .ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            Customer? customer =
                await _unitOfWork.Customers.GetByIdAsync(id);

            return customer is null
                ? null
                : customer.ToDto();
        }

        public async Task<List<CustomerDto>> SearchAsync(
            string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAllAsync();
            }

            string searchText =
                keyword.Trim().ToLower();

            List<Customer> customers =
                await _unitOfWork.Customers
                    .FindAsync(customer =>
                        customer.Name
                            .ToLower()
                            .Contains(searchText) ||

                        customer.PhoneNumber
                            .Contains(searchText) ||

                        (customer.Email != null &&
                         customer.Email
                            .ToLower()
                            .Contains(searchText)));

            return customers
                .OrderBy(customer => customer.Name)
                .Select(customer => customer.ToDto())
                .ToList();
        }

        public async Task<CustomerDto> CreateAsync(CustomerDto dto)
        {
            Customer customer = new()
            {
                Name = dto.Name.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),

                Email = string.IsNullOrWhiteSpace(dto.Email)
                    ? null
                    : dto.Email.Trim(),

                Address = dto.Address.Trim(),

                Notes = string.IsNullOrWhiteSpace(dto.Notes)
                    ? null
                    : dto.Notes.Trim()
            };

            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();

            return customer.ToDto();
        }

        public async Task<bool> UpdateAsync(CustomerDto dto)
        {
            Customer? customer =
                await _unitOfWork.Customers.GetByIdAsync(dto.Id);

            if (customer is null)
            {
                return false;
            }

            customer.Name = dto.Name.Trim();
            customer.PhoneNumber = dto.PhoneNumber.Trim();

            customer.Email = string.IsNullOrWhiteSpace(dto.Email)
                ? null
                : dto.Email.Trim();

            customer.Address = dto.Address.Trim();

            customer.Notes = string.IsNullOrWhiteSpace(dto.Notes)
                ? null
                : dto.Notes.Trim();

            customer.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Customers.Update(customer);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Customer? customer =
                await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer is null)
            {
                return false;
            }

            bool hasLinkedJobs =
                await _unitOfWork.ServiceJobs
                    .ExistsAsync(job =>
                        job.CustomerId == id);

            if (hasLinkedJobs)
            {
                throw new BusinessException(
                    "This customer cannot be deleted because service jobs are linked to it.");
            }

            _unitOfWork.Customers.Delete(customer);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<PagedResult<CustomerDto>> GetPagedAsync(
            string? keyword,
            string? sortBy,
            bool descending,
            int pageNumber,
            int pageSize)
        {
            pageNumber =
                Math.Max(
                    pageNumber,
                    1);

            pageSize =
                pageSize switch
                {
                    < 5 => 5,
                    > 100 => 100,
                    _ => pageSize
                };

            var result =
                await _unitOfWork.Customers
                    .GetPagedAsync(
                        keyword,
                        sortBy,
                        descending,
                        pageNumber,
                        pageSize);

            return new PagedResult<CustomerDto>
            {
                Items =
                    result.Items
                        .Select(customer =>
                            customer.ToDto())
                        .ToList(),

                CurrentPage =
                    pageNumber,

                PageSize =
                    pageSize,

                TotalItems =
                    result.TotalCount
            };
        }
    }
}
