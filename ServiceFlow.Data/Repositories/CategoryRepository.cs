using Microsoft.EntityFrameworkCore;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Data.Repositories
{
    public class CategoryRepository
        : GenericRepository<Category>,
          ICategoryRepository
    {
        public CategoryRepository(
            ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<(List<Category> Items, int TotalCount)>
            GetPagedAsync(
                string? keyword,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize)
        {
            IQueryable<Category> query =
                Context.Categories
                    .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText =
                    keyword.Trim().ToLower();

                query = query.Where(category =>
                    category.Name
                        .ToLower()
                        .Contains(searchText) ||

                    (category.Description != null &&
                     category.Description
                        .ToLower()
                        .Contains(searchText)));
            }

            int totalCount =
                await query.CountAsync();

            query =
                sortBy?.ToLower() switch
                {
                    "description" => descending
                        ? query
                            .OrderByDescending(category =>
                                category.Description)
                            .ThenByDescending(category =>
                                category.Id)
                        : query
                            .OrderBy(category =>
                                category.Description)
                            .ThenBy(category =>
                                category.Id),

                    _ => descending
                        ? query
                            .OrderByDescending(category =>
                                category.Name)
                            .ThenByDescending(category =>
                                category.Id)
                        : query
                            .OrderBy(category =>
                                category.Name)
                            .ThenBy(category =>
                                category.Id)
                };

            List<Category> items =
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
