using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceFlow.Business.DTOs;

namespace ServiceFlow.Web.ViewModels.Products
{
    public class ProductFormViewModel
    {
        public ProductDto Product { get; set; } = new();

        public IEnumerable<SelectListItem> Categories { get; set; }
            = new List<SelectListItem>();

        public IFormFile? ImageFile { get; set; }
    }
}