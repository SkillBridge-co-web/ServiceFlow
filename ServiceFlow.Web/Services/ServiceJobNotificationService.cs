using Microsoft.AspNetCore.Identity;
using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Identity;

namespace ServiceFlow.Web.Services
{
    public class ServiceJobNotificationService
        : IServiceJobNotificationService
    {
        private readonly IEmailService _emailService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ServiceJobNotificationService> _logger;

        public ServiceJobNotificationService(
            IEmailService emailService,
            UserManager<ApplicationUser> userManager,
            ILogger<ServiceJobNotificationService> logger)
        {
            _emailService = emailService;
            _userManager = userManager;
            _logger = logger;
        }

        // =========================================================
        // NEW JOB ASSIGNED
        // =========================================================

        public async Task NotifyJobAssignedAsync(
            ServiceJobDto job)
        {
            if (string.IsNullOrWhiteSpace(job.TechnicianId))
            {
                return;
            }

            ApplicationUser? technician =
                await GetTechnicianAsync(job.TechnicianId);

            if (technician is null)
            {
                return;
            }

            string products =
                BuildProductsHtml(job);

            string body =
                $"""
                <h2>New Service Job Assigned</h2>

                <p>Hello {technician.FullName},</p>

                <p>
                    A new service job has been assigned to you.
                </p>

                <p>
                    <strong>Job:</strong>
                    {job.Title}
                </p>

                <p>
                    <strong>Customer:</strong>
                    {job.CustomerName}
                </p>

                <p>
                    <strong>Scheduled Date:</strong>
                    {job.ScheduledDate:dd/MM/yyyy HH:mm}
                </p>

                <p>
                    <strong>Priority:</strong>
                    {job.Priority}
                </p>

                <p>
                    <strong>Products:</strong>
                    <br/>
                    {products}
                </p>

                <p>
                    Please log in to ServiceFlow
                    to view the complete job details.
                </p>
                """;

            await TrySendAsync(
                technician.Email!,
                "New Service Job Assigned - ServiceFlow",
                body);
        }

        // =========================================================
        // TECHNICIAN CHANGED
        // =========================================================

        public async Task NotifyTechnicianChangedAsync(
            ServiceJobDto oldJob,
            ServiceJobDto newJob)
        {
            if (oldJob.TechnicianId ==
                newJob.TechnicianId)
            {
                return;
            }

            // -----------------------------------------------------
            // Notify old technician
            // -----------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                oldJob.TechnicianId))
            {
                ApplicationUser? oldTechnician =
                    await GetTechnicianAsync(
                        oldJob.TechnicianId);

                if (oldTechnician is not null)
                {
                    string body =
                        $"""
                        <h2>Service Job Assignment Changed</h2>

                        <p>Hello {oldTechnician.FullName},</p>

                        <p>
                            You are no longer assigned to
                            the following service job.
                        </p>

                        <p>
                            <strong>Job:</strong>
                            {newJob.Title}
                        </p>

                        <p>
                            <strong>Customer:</strong>
                            {newJob.CustomerName}
                        </p>

                        <p>
                            <strong>Scheduled Date:</strong>
                            {newJob.ScheduledDate:dd/MM/yyyy HH:mm}
                        </p>

                        <p>
                            The job has been assigned to
                            another technician.
                        </p>

                        <p>
                            No further action is required
                            from you for this job.
                        </p>
                        """;

                    await TrySendAsync(
                        oldTechnician.Email!,
                        "Service Job Assignment Changed - ServiceFlow",
                        body);
                }
            }

            // -----------------------------------------------------
            // Notify new technician
            // -----------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                newJob.TechnicianId))
            {
                ApplicationUser? newTechnician =
                    await GetTechnicianAsync(
                        newJob.TechnicianId);

                if (newTechnician is not null)
                {
                    string products =
                        BuildProductsHtml(newJob);

                    string body =
                        $"""
                        <h2>Service Job Assigned to You</h2>

                        <p>Hello {newTechnician.FullName},</p>

                        <p>
                            A service job has been assigned
                            to you.
                        </p>

                        <p>
                            <strong>Job:</strong>
                            {newJob.Title}
                        </p>

                        <p>
                            <strong>Customer:</strong>
                            {newJob.CustomerName}
                        </p>

                        <p>
                            <strong>Scheduled Date:</strong>
                            {newJob.ScheduledDate:dd/MM/yyyy HH:mm}
                        </p>

                        <p>
                            <strong>Priority:</strong>
                            {newJob.Priority}
                        </p>

                        <p>
                            <strong>Products:</strong>
                            <br/>
                            {products}
                        </p>

                        <p>
                            Please log in to ServiceFlow
                            to view the complete job details.
                        </p>
                        """;

                    await TrySendAsync(
                        newTechnician.Email!,
                        "Service Job Assigned to You - ServiceFlow",
                        body);
                }
            }
        }

        // =========================================================
        // SCHEDULE CHANGED
        // =========================================================

        public async Task NotifyScheduleChangedAsync(
            ServiceJobDto job,
            DateTime oldScheduledDate)
        {
            if (string.IsNullOrWhiteSpace(
                job.TechnicianId))
            {
                return;
            }

            if (job.ScheduledDate ==
                oldScheduledDate)
            {
                return;
            }

            ApplicationUser? technician =
                await GetTechnicianAsync(
                    job.TechnicianId);

            if (technician is null)
            {
                return;
            }

            string body =
                $"""
                <h2>Service Job Rescheduled</h2>

                <p>Hello {technician.FullName},</p>

                <p>
                    The scheduled date for one of
                    your service jobs has changed.
                </p>

                <p>
                    <strong>Job:</strong>
                    {job.Title}
                </p>

                <p>
                    <strong>Customer:</strong>
                    {job.CustomerName}
                </p>

                <p>
                    <strong>Previous Date:</strong>
                    {oldScheduledDate:dd/MM/yyyy HH:mm}
                </p>

                <p>
                    <strong>New Date:</strong>
                    {job.ScheduledDate:dd/MM/yyyy HH:mm}
                </p>

                <p>
                    Please log in to ServiceFlow
                    to view the updated job.
                </p>
                """;

            await TrySendAsync(
                technician.Email!,
                "Service Job Rescheduled - ServiceFlow",
                body);
        }

        // =========================================================
        // JOB CANCELLED
        // =========================================================

        public async Task NotifyJobCancelledAsync(
            ServiceJobDto job)
        {
            if (string.IsNullOrWhiteSpace(
                job.TechnicianId))
            {
                return;
            }

            ApplicationUser? technician =
                await GetTechnicianAsync(
                    job.TechnicianId);

            if (technician is null)
            {
                return;
            }

            string body =
                $"""
                <h2>Service Job Cancelled</h2>

                <p>Hello {technician.FullName},</p>

                <p>
                    The following service job
                    has been cancelled.
                </p>

                <p>
                    <strong>Job:</strong>
                    {job.Title}
                </p>

                <p>
                    <strong>Customer:</strong>
                    {job.CustomerName}
                </p>

                <p>
                    <strong>Scheduled Date:</strong>
                    {job.ScheduledDate:dd/MM/yyyy HH:mm}
                </p>

                <p>
                    No further action is required
                    for this job.
                </p>
                """;

            await TrySendAsync(
                technician.Email!,
                "Service Job Cancelled - ServiceFlow",
                body);
        }

        // =========================================================
        // GET TECHNICIAN
        // =========================================================

        private async Task<ApplicationUser?>
            GetTechnicianAsync(
                string technicianId)
        {
            ApplicationUser? technician =
                await _userManager.FindByIdAsync(
                    technicianId);

            if (technician is null)
            {
                _logger.LogWarning(
                    "Technician {TechnicianId} was not found.",
                    technicianId);

                return null;
            }

            if (!technician.IsActive)
            {
                _logger.LogWarning(
                    "Notification skipped because technician {TechnicianId} is inactive.",
                    technicianId);

                return null;
            }

            if (string.IsNullOrWhiteSpace(
                technician.Email))
            {
                _logger.LogWarning(
                    "Notification skipped because technician {TechnicianId} has no email.",
                    technicianId);

                return null;
            }

            return technician;
        }

        // =========================================================
        // SEND EMAIL SAFELY
        // =========================================================

        private async Task TrySendAsync(
            string email,
            string subject,
            string body)
        {
            try
            {
                await _emailService.SendEmailAsync(
                    email,
                    subject,
                    body);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Service job notification could not be sent to {Email}.",
                    email);

                // Do NOT throw the exception.
                //
                // If email fails, the actual service-job operation
                // must still remain successful.
            }
        }

        // =========================================================
        // PRODUCTS
        // =========================================================

        private static string BuildProductsHtml(
            ServiceJobDto job)
        {
            if (job.Items is null ||
                !job.Items.Any())
            {
                return "No products assigned.";
            }

            return string.Join(
                "<br/>",
                job.Items.Select(item =>
                    $"{item.ProductName} × {item.Quantity}"));
        }
    }
}