using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;
using ServiceFlow.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Data.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Specialization { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ServiceJob> AssignedJobs { get; set; }
            = new List<ServiceJob>();
    }
}