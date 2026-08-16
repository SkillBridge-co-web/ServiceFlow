using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Business.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required(
            ErrorMessage = "Product name is required.")]
        [StringLength(
            100,
            MinimumLength = 2,
            ErrorMessage =
                "Product name must be between 2 and 100 characters.")]
        public string Name { get; set; }
            = string.Empty;

        [StringLength(
            100,
            ErrorMessage =
                "Model cannot exceed 100 characters.")]
        public string? Model { get; set; }

        [StringLength(
            100,
            ErrorMessage =
                "Serial number cannot exceed 100 characters.")]
        [Display(Name = "Serial Number")]
        public string? SerialNumber { get; set; }
        [Range(
            typeof(decimal),
            "0",
            "999999999.99",
            ErrorMessage =
                "Price cannot be negative.")]
       
        public decimal Price { get; set; }

        [Range(
            0,
            int.MaxValue,
            ErrorMessage =
                "Stock quantity cannot be negative.")]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; }

        public string? ImagePath { get; set; }

        [Range(
            1,
            int.MaxValue,
            ErrorMessage =
                "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
            = string.Empty;
    }
}