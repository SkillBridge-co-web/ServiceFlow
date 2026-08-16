using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Interfaces.Repositories;
using ServiceFlow.Business.Mappings;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            List<Category> categories =
                await _unitOfWork.Categories.GetAllAsync();

            return categories
                .OrderBy(category => category.Name)
                .Select(category => category.ToDto())
                .ToList();
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            Category? category =
                await _unitOfWork.Categories.GetByIdAsync(id);

            return category is null
                ? null
                : category.ToDto();
        }

        public async Task<List<CategoryDto>> SearchAsync(string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return await GetAllAsync();
            }

            string searchText =
                keyword.Trim().ToLower();

            List<Category> categories =
                await _unitOfWork.Categories
                    .FindAsync(category =>
                        category.Name
                            .ToLower()
                            .Contains(searchText) ||

                        (category.Description != null &&
                         category.Description
                            .ToLower()
                            .Contains(searchText)));

            return categories
                .OrderBy(category => category.Name)
                .Select(category => category.ToDto())
                .ToList();
        }

        public async Task<bool> NameExistsAsync(
            string name,
            int? excludedId = null)
        {
            string normalizedName =
                name.Trim().ToLower();

            return await _unitOfWork.Categories
                .ExistsAsync(category =>
                    category.Name
                        .ToLower() ==
                        normalizedName &&

                    (!excludedId.HasValue ||
                     category.Id !=
                        excludedId.Value));
        }

        public async Task CreateAsync(CategoryDto dto)
        {
            Category category = new()
            {
                Name = dto.Name.Trim(),

                Description =
                    string.IsNullOrWhiteSpace(dto.Description)
                        ? null
                        : dto.Description.Trim()
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(CategoryDto dto)
        {
            Category? category =
                await _unitOfWork.Categories.GetByIdAsync(dto.Id);

            if (category is null)
            {
                return false;
            }

            category.Name = dto.Name.Trim();

            category.Description =
                string.IsNullOrWhiteSpace(dto.Description)
                    ? null
                    : dto.Description.Trim();

            category.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            Category? category =
                await _unitOfWork.Categories.GetByIdAsync(id);

            if (category is null)
            {
                return false;
            }

            bool hasProducts =
                await _unitOfWork.Products
                    .ExistsAsync(product =>
                        product.CategoryId == id);

            if (hasProducts)
            {
                throw new BusinessException(
                    "This category cannot be deleted because products are using it.");
            }

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<PagedResult<CategoryDto>> GetPagedAsync(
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
                await _unitOfWork.Categories
                    .GetPagedAsync(
                        keyword,
                        sortBy,
                        descending,
                        pageNumber,
                        pageSize);

            return new PagedResult<CategoryDto>
            {
                Items =
                    result.Items
                        .Select(category =>
                            category.ToDto())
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
