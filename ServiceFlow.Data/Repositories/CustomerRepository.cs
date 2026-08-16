using Microsoft.EntityFrameworkCore;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Data.Repositories
{
    public class CustomerRepository
        : GenericRepository<Customer>,
          ICustomerRepository
    {
        public CustomerRepository(
            ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<(List<Customer> Items, int TotalCount)>
            GetPagedAsync(
                string? keyword,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize)
        {
            IQueryable<Customer> query =
                Context.Customers
                    .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText =
                    keyword.Trim().ToLower();

                query = query.Where(customer =>
                    customer.Name
                        .ToLower()
                        .Contains(searchText) ||

                    customer.PhoneNumber
                        .Contains(searchText) ||

                    (customer.Email != null &&
                     customer.Email
                        .ToLower()
                        .Contains(searchText)));
            }

            int totalCount =
                await query.CountAsync();

            query =
                sortBy?.ToLower() switch
                {
                    "phone" => descending
                        ? query
                            .OrderByDescending(customer =>
                                customer.PhoneNumber)
                            .ThenByDescending(customer =>
                                customer.Id)
                        : query
                            .OrderBy(customer =>
                                customer.PhoneNumber)
                            .ThenBy(customer =>
                                customer.Id),

                    "email" => descending
                        ? query
                            .OrderByDescending(customer =>
                                customer.Email)
                            .ThenByDescending(customer =>
                                customer.Id)
                        : query
                            .OrderBy(customer =>
                                customer.Email)
                            .ThenBy(customer =>
                                customer.Id),

                    "address" => descending
                        ? query
                            .OrderByDescending(customer =>
                                customer.Address)
                            .ThenByDescending(customer =>
                                customer.Id)
                        : query
                            .OrderBy(customer =>
                                customer.Address)
                            .ThenBy(customer =>
                                customer.Id),

                    _ => descending
                        ? query
                            .OrderByDescending(customer =>
                                customer.Name)
                            .ThenByDescending(customer =>
                                customer.Id)
                        : query
                            .OrderBy(customer =>
                                customer.Name)
                            .ThenBy(customer =>
                                customer.Id)
                };

            List<Customer> items =
                await query
                    .Skip(
                        (pageNumber - 1) *
                        pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            return (
                items,
                totalCount);
        }
    }
}
