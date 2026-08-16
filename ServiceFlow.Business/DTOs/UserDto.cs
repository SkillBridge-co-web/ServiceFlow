using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Business.DTOs
{
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Specialization { get; set; }

        public string Role { get; set; } = string.Empty;

        [Display(Name = "Active Account")]
        public bool IsActive { get; set; }
    }
}