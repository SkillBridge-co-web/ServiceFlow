using System.ComponentModel.DataAnnotations;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Web.ViewModels.ServiceJobs
{
    public class UpdateJobStatusViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "New Status")]
        public JobStatus NewStatus { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
