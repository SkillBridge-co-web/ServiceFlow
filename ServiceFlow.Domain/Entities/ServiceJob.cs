using ServiceFlow.Domain.Common;
using ServiceFlow.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ServiceFlow.Domain.Entities
{
    public class ServiceJob : BaseEntity
    {
        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string ProblemDescription { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? TechnicianNotes { get; set; }

        public DateTime ScheduledDate { get; set; }
        public DateTime? WarrantyExpirationDate { get; set; }
        public DateTime? CompletedAt { get; set; }

        public JobStatus Status { get; set; } = JobStatus.Pending;

        public JobPriority Priority { get; set; } = JobPriority.Medium;

        // Customer relationship
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;
        public string? TechnicianId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal NetPrice { get; set; }
       
        public bool StockDeducted { get; set; }

        public ICollection<JobItem> Items { get; set; }
            = new List<JobItem>();

        // ASP.NET Identity user ID of the assigned technician
        

        public ICollection<JobStatusHistory> StatusHistory { get; set; }
            = new List<JobStatusHistory>();
    }
}