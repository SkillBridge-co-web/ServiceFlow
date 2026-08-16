using Microsoft.EntityFrameworkCore;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Data.Data;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Data.Repositories
{
    public class ProductRepository
        : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        // Get all products with Category information
        public async Task<List<Product>> GetAllWithDetailsAsync()
        {
            return await Context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .OrderBy(product => product.Name)
                .ToListAsync();
        }

        // Get one product with Category information
        public async Task<Product?> GetByIdWithDetailsAsync(int id)
        {
            return await Context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product =>
                    product.Id == id);
        }

        // Search/filter products
        public async Task<List<Product>> SearchWithDetailsAsync(
            string? keyword,
            int? categoryId)
        {
            IQueryable<Product> query =
                Context.Products
                    .AsNoTracking()
                    .Include(product =>
                        product.Category);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText =
                    keyword.Trim().ToLower();

                query = query.Where(product =>
                    product.Name
                        .ToLower()
                        .Contains(searchText) ||

                    (product.Model != null &&
                     product.Model
                        .ToLower()
                        .Contains(searchText)) ||

                    (product.SerialNumber != null &&
                     product.SerialNumber
                        .ToLower()
                        .Contains(searchText)) ||

                    (product.Category != null &&
                     product.Category.Name != null &&
                     product.Category.Name
                        .ToLower()
                        .Contains(searchText)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(product =>
                    product.CategoryId ==
                    categoryId.Value);
            }

            return await query
                .OrderBy(product =>
                    product.Name)
                .ToListAsync();
        }

        public async Task<(List<Product> Items, int TotalCount)>
            GetPagedWithDetailsAsync(
                string? keyword,
                int? categoryId,
                string? sortBy,
                bool descending,
                int pageNumber,
                int pageSize)
        {
            IQueryable<Product> query =
                Context.Products
                    .AsNoTracking()
                    .Include(product =>
                        product.Category);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchText =
                    keyword.Trim().ToLower();

                query = query.Where(product =>
                    product.Name
                        .ToLower()
                        .Contains(searchText) ||

                    (product.Model != null &&
                     product.Model
                        .ToLower()
                        .Contains(searchText)) ||

                    (product.SerialNumber != null &&
                     product.SerialNumber
                        .ToLower()
                        .Contains(searchText)) ||

                    (product.Category != null &&
                     product.Category.Name != null &&
                     product.Category.Name
                        .ToLower()
                        .Contains(searchText)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(product =>
                    product.CategoryId ==
                    categoryId.Value);
            }

            int totalCount =
                await query.CountAsync();

            query =
                sortBy?.ToLower() switch
                {
                    "model" => descending
                        ? query
                            .OrderByDescending(product =>
                                product.Model)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.Model)
                            .ThenBy(product =>
                                product.Id),

                    "serial" => descending
                        ? query
                            .OrderByDescending(product =>
                                product.SerialNumber)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.SerialNumber)
                            .ThenBy(product =>
                                product.Id),

                    "price" => descending
                        ? query
                            .OrderByDescending(product =>
                                product.Price)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.Price)
                            .ThenBy(product =>
                                product.Id),

                    "stock" => descending
                        ? query
                            .OrderByDescending(product =>
                                product.StockQuantity)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.StockQuantity)
                            .ThenBy(product =>
                                product.Id),

                    "category" => descending
                        ? query
                            .OrderByDescending(product =>
                                product.Category!.Name)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.Category!.Name)
                            .ThenBy(product =>
                                product.Id),

                    _ => descending
                        ? query
                            .OrderByDescending(product =>
                                product.Name)
                            .ThenByDescending(product =>
                                product.Id)
                        : query
                            .OrderBy(product =>
                                product.Name)
                            .ThenBy(product =>
                                product.Id)
                };

            List<Product> items =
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
