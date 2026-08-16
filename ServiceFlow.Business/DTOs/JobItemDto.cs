using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Business.DTOs
{
    public class JobItemDto
    {
        public int Id { get; set; }

        [Required]
        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Please select a product.")]
        public int ProductId { get; set; }

        public string ProductName { get; set; }
            = string.Empty;

        [Required]
        [Range(
            1,
            int.MaxValue,
            ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;
    }
}