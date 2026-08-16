using ServiceFlow.Business.DTOs;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Business.Mappings
{
    public static class ProductMappingExtensions
    {
        public static ProductDto ToDto(this Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Model = product.Model,
                SerialNumber = product.SerialNumber,
               

                Price = product.Price,

                StockQuantity =
                    product.StockQuantity,

                ImagePath =
                    product.ImagePath,

                CategoryId =
                    product.CategoryId,

                CategoryName =
                    product.Category?.Name ?? string.Empty
            };
        }
    }
}