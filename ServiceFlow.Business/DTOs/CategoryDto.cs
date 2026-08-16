using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Business.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required(
            ErrorMessage =
                "Category name is required.")]
        [StringLength(
            100,
            MinimumLength = 2,
            ErrorMessage =
                "Category name must be between 2 and 100 characters.")]
        public string Name { get; set; }
            = string.Empty;

        [StringLength(
            300,
            ErrorMessage =
                "Description cannot exceed 300 characters.")]
        public string? Description { get; set; }
    }
}