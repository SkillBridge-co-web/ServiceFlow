

using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Mappings
{
    public static class CategoryMappingExtensions
    {
        public static CategoryDto ToDto(this Category category)
        {
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }
    }
}
