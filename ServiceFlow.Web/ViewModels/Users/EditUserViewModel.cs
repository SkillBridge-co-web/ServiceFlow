using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Web.ViewModels.Users
{
    public class EditUserViewModel
    {
        [Required]
        public string Id { get; set; }
            = string.Empty;

        [Required]
        [StringLength(
            100,
            MinimumLength = 2,
            ErrorMessage =
                "Full name must be between 2 and 100 characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }
            = string.Empty;

        [Required]
        [EmailAddress(
            ErrorMessage =
                "Please enter a valid email address.")]
        public string Email { get; set; }
            = string.Empty;

        [Required]
        public string Role { get; set; }
            = string.Empty;

        [StringLength(
            100,
            ErrorMessage =
                "Specialization cannot exceed 100 characters.")]
        public string? Specialization { get; set; }

        [Display(Name = "Active Account")]
        public bool IsActive { get; set; }
    }
}