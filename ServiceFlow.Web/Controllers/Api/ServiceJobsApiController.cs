using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Identity;
using ServiceFlow.Domain.Enums;

namespace ServiceFlow.Web.Controllers.Api
{
    [ApiController]
    [Route("api/servicejobs")]
    [Authorize]
    public class ServiceJobsApiController : ControllerBase
    {
        private readonly IServiceJobService _serviceJobService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IServiceJobNotificationService _notificationService;

        public ServiceJobsApiController(
            IServiceJobService serviceJobService,
            UserManager<ApplicationUser> userManager,
            IServiceJobNotificationService notificationService)
        {
            _serviceJobService =
                serviceJobService;

            _userManager =
                userManager;

            _notificationService =
                notificationService;
        }


        // ============================================================
        // GET ALL
        // GET: /api/servicejobs
        // ============================================================

        [HttpGet]
        [Authorize(Roles = "Admin,Sales")]
        public async Task<ActionResult<List<ServiceJobDto>>> GetAll()
        {
            List<ServiceJobDto> jobs =
                await _serviceJobService.GetAllAsync();

            return Ok(jobs);
        }


        // ============================================================
        // GET BY ID
        // GET: /api/servicejobs/5
        // ============================================================

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Sales,Technician")]
        public async Task<ActionResult<ServiceJobDto>> GetById(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService.GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            if (User.IsInRole("Technician"))
            {
                string? currentUserId =
                    _userManager.GetUserId(User);

                if (job.TechnicianId != currentUserId)
                {
                    return Forbid();
                }
            }

            return Ok(job);
        }


        // ============================================================
        // GET TECHNICIAN JOBS
        // GET: /api/servicejobs/my
        // ============================================================

        [HttpGet("my")]
        [Authorize(Roles = "Technician")]
        public async Task<ActionResult<List<ServiceJobDto>>> GetMyJobs()
        {
            string? technicianId =
                _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(
                technicianId))
            {
                return Unauthorized();
            }

            List<ServiceJobDto> jobs =
                await _serviceJobService
                    .GetTechnicianJobsAsync(
                        technicianId);

            return Ok(jobs);
        }


        // ============================================================
        // CREATE
        // POST: /api/servicejobs
        // ============================================================

        [HttpPost]
        [Authorize(Roles = "Admin,Sales")]
        public async Task<IActionResult> Create(
            ServiceJobDto dto)
        {
            IActionResult? technicianValidation =
                await ValidateTechnicianAsync(
                    dto.TechnicianId);

            if (technicianValidation is not null)
            {
                return technicianValidation;
            }

            try
            {
                await _serviceJobService
                    .CreateAsync(dto);
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new
                    {
                        message = ex.Message
                    });
            }

            return Ok(
                new
                {
                    message =
                        "Service job created successfully."
                });
        }


        // ============================================================
        // UPDATE
        // PUT: /api/servicejobs/5
        // ============================================================

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Sales")]
        public async Task<IActionResult> Update(
            int id,
            ServiceJobDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The route ID does not match the service job ID."
                    });
            }

            ServiceJobDto? oldJob =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (oldJob is null)
            {
                return NotFound();
            }

            IActionResult? technicianValidation =
                await ValidateTechnicianAsync(
                    dto.TechnicianId);

            if (technicianValidation is not null)
            {
                return technicianValidation;
            }

            try
            {
                bool updated =
                    await _serviceJobService
                        .UpdateAsync(dto);

                if (!updated)
                {
                    return NotFound();
                }
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new
                    {
                        message = ex.Message
                    });
            }

            ServiceJobDto? newJob =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (newJob is not null)
            {
                bool technicianChanged =
                    oldJob.TechnicianId !=
                    newJob.TechnicianId;

                bool scheduledDateChanged =
                    oldJob.ScheduledDate !=
                    newJob.ScheduledDate;

                if (technicianChanged)
                {
                    await _notificationService
                        .NotifyTechnicianChangedAsync(
                            oldJob,
                            newJob);
                }
                else if (scheduledDateChanged)
                {
                    await _notificationService
                        .NotifyScheduleChangedAsync(
                            newJob,
                            oldJob.ScheduledDate);
                }
            }

            return NoContent();
        }


        // ============================================================
        // UPDATE STATUS
        // PUT: /api/servicejobs/5/status
        // ============================================================

        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin,Technician")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            JobStatus newStatus)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            string? currentUserId =
                _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(
                currentUserId))
            {
                return Unauthorized();
            }

            if (User.IsInRole("Technician") &&
                job.TechnicianId != currentUserId)
            {
                return Forbid();
            }

            JobStatus oldStatus =
                job.Status;

            try
            {
                bool updated =
                    await _serviceJobService
                        .UpdateStatusAsync(
                            id,
                            newStatus,
                            currentUserId,
                            null);

                if (!updated)
                {
                    return NotFound();
                }
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new
                    {
                        message = ex.Message
                    });
            }

            if (oldStatus != JobStatus.Cancelled &&
                newStatus == JobStatus.Cancelled)
            {
                await _notificationService
                    .NotifyJobCancelledAsync(job);
            }

            return NoContent();
        }


        // ============================================================
        // DELETE
        // DELETE: /api/servicejobs/5
        // ============================================================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {
            try
            {
                bool deleted =
                    await _serviceJobService
                        .DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound();
                }
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new
                    {
                        message = ex.Message
                    });
            }

            return NoContent();
        }


        // ============================================================
        // TECHNICIAN VALIDATION
        // ============================================================

        private async Task<IActionResult?>
            ValidateTechnicianAsync(
                string? technicianId)
        {
            if (string.IsNullOrWhiteSpace(
                technicianId))
            {
                return null;
            }

            ApplicationUser? technician =
                await _userManager
                    .FindByIdAsync(
                        technicianId);

            if (technician is null)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The selected technician does not exist."
                    });
            }

            if (!technician.IsActive)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The selected technician is inactive."
                    });
            }

            bool isTechnician =
                await _userManager
                    .IsInRoleAsync(
                        technician,
                        "Technician");

            if (!isTechnician)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The selected user is not a technician."
                    });
            }

            return null;
        }
    }
}