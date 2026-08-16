using System.ComponentModel.DataAnnotations;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Business.DTOs
{
    public class ServiceJobDto
    {
        public int Id { get; set; }

        [Required(
            ErrorMessage =
                "Job title is required.")]
        [StringLength(
            150,
            MinimumLength = 2,
            ErrorMessage =
                "Job title must be between 2 and 150 characters.")]
        public string Title { get; set; }
            = string.Empty;

        [Required(
            ErrorMessage =
                "Problem description is required.")]
        [StringLength(
            1000,
            MinimumLength = 5,
            ErrorMessage =
                "Problem description must be between 5 and 1000 characters.")]
        [Display(Name = "Problem Description")]
        public string ProblemDescription { get; set; }
            = string.Empty;

        [Range(
            1,
            int.MaxValue,
            ErrorMessage =
                "Please select a customer.")]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
            = string.Empty;

        [Display(Name = "Technician")]
        public string? TechnicianId { get; set; }

        public string TechnicianName { get; set; }
            = string.Empty;

        [Display(Name = "Scheduled Date")]
        public DateTime ScheduledDate { get; set; }

        [Display(Name = "Warranty Expiration Date")]
        [DataType(DataType.Date)]
        public DateTime? WarrantyExpirationDate { get; set; }

        public DateTime? CompletedAt { get; set; }

        [EnumDataType(
     typeof(JobStatus),
     ErrorMessage = "Invalid job status.")]
        public JobStatus Status { get; set; }
     = JobStatus.Pending;

        [EnumDataType(
            typeof(JobPriority),
            ErrorMessage =
                "Please select a valid priority.")]
        public JobPriority Priority { get; set; }

        [Range(
            typeof(decimal),
            "0",
            "999999999.99",
            ErrorMessage =
                "Net job price cannot be negative.")]
        [Display(Name = "Net Job Price")]
        public decimal NetPrice { get; set; }

        [StringLength(
            1000,
            ErrorMessage =
                "Technician notes cannot exceed 1000 characters.")]
        [Display(Name = "Technician Notes")]
        public string? TechnicianNotes { get; set; }

        public bool StockDeducted { get; set; }

        [MinLength(
            1,
            ErrorMessage =
                "Please add at least one product to the job.")]
        public List<JobItemDto> Items { get; set; }
            = new();

        public bool IsOverdue =>
            ScheduledDate < DateTime.Now &&
            Status != JobStatus.Completed &&
            Status != JobStatus.Cancelled;

        public bool IsWarrantyExpired =>
            WarrantyExpirationDate.HasValue &&
            WarrantyExpirationDate.Value.Date <
            DateTime.Today;

        public bool IsWarrantyExpiringSoon =>
            WarrantyExpirationDate.HasValue &&
            WarrantyExpirationDate.Value.Date >=
            DateTime.Today &&
            WarrantyExpirationDate.Value.Date <=
            DateTime.Today.AddDays(30);
    }
}