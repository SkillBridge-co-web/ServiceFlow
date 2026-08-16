using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Web.ViewModels.Users
{
    public class CreateUserViewModel
    {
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
        [StringLength(
            100,
            MinimumLength = 6,
            ErrorMessage =
                "Password must contain at least 6 characters.")]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage =
                "Password must contain at least one uppercase letter, one lowercase letter, and one number.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
            = string.Empty;

        [Required]
        [Compare(
            nameof(Password),
            ErrorMessage =
                "Password and confirmation password do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
            = string.Empty;

        [Required]
        public string Role { get; set; }
            = "Technician";

        [StringLength(
            100,
            ErrorMessage =
                "Specialization cannot exceed 100 characters.")]
        public string? Specialization { get; set; }

        [Display(Name = "Active Account")]
        public bool IsActive { get; set; }
            = true;
    }
}