using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Mappings;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork =
                unitOfWork;
        }

        // ============================================================
        // GET ALL
        // ============================================================

        public async Task<List<ProductDto>>
            GetAllAsync()
        {
            List<Product> products =
                await _unitOfWork.Products
                    .GetAllWithDetailsAsync();

            return products
                .Select(product =>
                    product.ToDto())
                .ToList();
        }

        // ============================================================
        // GET BY ID
        // ============================================================

        public async Task<ProductDto?>
            GetByIdAsync(
                int id)
        {
            Product? product =
                await _unitOfWork.Products
                    .GetByIdWithDetailsAsync(
                        id);

            return product is null
                ? null
                : product.ToDto();
        }

        // ============================================================
        // SEARCH
        // ============================================================

        public async Task<List<ProductDto>>
            SearchAsync(
                string? keyword,
                int? categoryId)
        {
            List<Product> products =
                await _unitOfWork.Products
                    .SearchWithDetailsAsync(
                        keyword,
                        categoryId);

            return products
                .Select(product =>
                    product.ToDto())
                .ToList();
        }

        // ============================================================
        // CREATE
        // ============================================================

        public async Task CreateAsync(
            ProductDto dto)
        {
            Product product = new()
            {
                Name =
                    dto.Name.Trim(),

                Model =
                    string.IsNullOrWhiteSpace(
                        dto.Model)
                        ? null
                        : dto.Model.Trim(),

                SerialNumber =
                    string.IsNullOrWhiteSpace(
                        dto.SerialNumber)
                        ? null
                        : dto.SerialNumber.Trim(),

                Price =
                    dto.Price,

                StockQuantity =
                    dto.StockQuantity,

                ImagePath =
                    dto.ImagePath,

                CategoryId =
                    dto.CategoryId
            };

            await _unitOfWork.Products
                .AddAsync(product);

            await _unitOfWork
                .SaveChangesAsync();
        }

        // ============================================================
        // UPDATE
        // ============================================================

        public async Task<bool> UpdateAsync(
            ProductDto dto)
        {
            Product? product =
                await _unitOfWork.Products
                    .GetByIdAsync(
                        dto.Id);

            if (product is null)
            {
                return false;
            }

            product.Name =
                dto.Name.Trim();

            product.Model =
                string.IsNullOrWhiteSpace(
                    dto.Model)
                    ? null
                    : dto.Model.Trim();

            product.SerialNumber =
                string.IsNullOrWhiteSpace(
                    dto.SerialNumber)
                    ? null
                    : dto.SerialNumber.Trim();

            product.Price =
                dto.Price;

            product.StockQuantity =
                dto.StockQuantity;

            product.ImagePath =
                dto.ImagePath;

            product.CategoryId =
                dto.CategoryId;

            product.UpdatedAt =
                DateTime.UtcNow;

            _unitOfWork.Products
                .Update(product);

            await _unitOfWork
                .SaveChangesAsync();

            return true;
        }

        // ============================================================
        // DELETE
        // ============================================================

        public async Task<bool> DeleteAsync(
            int id)
        {
            Product? product =
                await _unitOfWork.Products
                    .GetByIdAsync(id);

            if (product is null)
            {
                return false;
            }

            bool isUsedInJobs =
                await _unitOfWork.JobItems
                    .ExistsAsync(item =>
                        item.ProductId == id);

            if (isUsedInJobs)
            {
                throw new BusinessException(
                    "This product cannot be deleted because it has already been used in one or more service jobs.");
            }

            _unitOfWork.Products
                .Delete(product);

            await _unitOfWork
                .SaveChangesAsync();

            return true;
        }

        // ============================================================
        // PAGING + FILTERING + SORTING
        // ============================================================

        public async Task<PagedResult<ProductDto>>
            GetPagedAsync(
                string? keyword,
                int? categoryId,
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
                await _unitOfWork.Products
                    .GetPagedWithDetailsAsync(
                        keyword,
                        categoryId,
                        sortBy,
                        descending,
                        pageNumber,
                        pageSize);

            return new PagedResult<ProductDto>
            {
                Items =
                    result.Items
                        .Select(product =>
                            product.ToDto())
                        .ToList(),

                CurrentPage =
                    pageNumber,

                PageSize =
                    pageSize,

                TotalItems =
                    result.TotalCount
            };
        }

        // ============================================================
        // SERIAL NUMBER UNIQUE CHECK
        // ============================================================

        public async Task<bool>
            SerialNumberExistsAsync(
                string? serialNumber,
                int? excludedId = null)
        {
            if (string.IsNullOrWhiteSpace(
                serialNumber))
            {
                return false;
            }

            string value =
                serialNumber
                    .Trim()
                    .ToLower();

            return await _unitOfWork.Products
                .ExistsAsync(product =>
                    product.SerialNumber != null &&
                    product.SerialNumber
                        .ToLower() == value &&
                    (!excludedId.HasValue ||
                     product.Id !=
                        excludedId.Value));
        }
    }
}
