using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Identity;
using ServiceFlow.Domain.Enums;
using ServiceFlow.Web.ViewModels.ServiceJobs;

namespace ServiceFlow.Web.Controllers
{
    [Authorize]
    public class ServiceJobsController : Controller
    {
        private readonly IServiceJobService _serviceJobService;
        private readonly ICustomerService _customerService;
        private readonly IProductService _productService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IServiceJobNotificationService _notificationService;

        public ServiceJobsController(
            IServiceJobService serviceJobService,
            ICustomerService customerService,
            IProductService productService,
            UserManager<ApplicationUser> userManager,
            IServiceJobNotificationService notificationService)
        {
            _serviceJobService = serviceJobService;
            _customerService = customerService;
            _productService = productService;
            _userManager = userManager;
            _notificationService = notificationService;
        }

        // ============================================================
        // INDEX
        // ============================================================

        [Authorize(Roles = "Admin,Sales")]
        public async Task<IActionResult> Index(
            string? search,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            string? sortBy,
            bool descending = false,
            int pageNumber = 1,
            int pageSize = 10)
        {
            sortBy ??= "title";

            PagedResult<ServiceJobDto> jobs =
                await _serviceJobService.GetPagedAsync(
                    search,
                    status,
                    priority,
                    technicianId,
                    sortBy,
                    descending,
                    pageNumber,
                    pageSize);

            await AddTechnicianNamesAsync(
                jobs.Items);

            ViewBag.Search =
                search;

            ViewBag.Status =
                status;

            ViewBag.Priority =
                priority;

            ViewBag.TechnicianId =
                technicianId;

            ViewBag.SortBy =
                sortBy;

            ViewBag.Descending =
                descending;

            ViewBag.Technicians =
                new SelectList(
                    await GetTechniciansAsync(),
                    "Id",
                    "FullName",
                    technicianId);

            return View(jobs);
        }

        // ============================================================
        // DETAILS
        // ============================================================

        [Authorize(Roles = "Admin,Sales,Technician")]
        public async Task<IActionResult> Details(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            if (User.IsInRole("Technician"))
            {
                string? currentUserId =
                    _userManager
                        .GetUserId(User);

                if (job.TechnicianId !=
                    currentUserId)
                {
                    return Forbid();
                }
            }

            await AddTechnicianNameAsync(
                job);

            return View(job);
        }

        // ============================================================
        // CREATE - GET
        // ============================================================

        [Authorize(Roles = "Admin,Sales")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ServiceJobFormViewModel model =
                new();

            model.ServiceJob.Items.Add(
                new JobItemDto
                {
                    Quantity = 1
                });

            model.ServiceJob.ScheduledDate =
                DateTime.Now.AddHours(1);

            await LoadDropdownsAsync(model);

            return View(model);
        }

        // ============================================================
        // CREATE - POST
        // ============================================================

        [Authorize(Roles = "Admin,Sales")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ServiceJobFormViewModel model)
        {
            await ValidateJobFormAsync(
                model.ServiceJob);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    model);

                return View(model);
            }

            try
            {
                await _serviceJobService
                    .CreateAsync(
                        model.ServiceJob);
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                await LoadDropdownsAsync(
                    model);

                return View(model);
            }

            // Fill information needed by notification.
            await FillJobNotificationInformationAsync(
                model.ServiceJob);

            if (!string.IsNullOrWhiteSpace(
                model.ServiceJob.TechnicianId))
            {
                await _notificationService
                    .NotifyJobAssignedAsync(
                        model.ServiceJob);
            }

            TempData["SuccessMessage"] =
                "Service job created successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // EDIT - GET
        // ============================================================

        [Authorize(Roles = "Admin,Sales")]
        [HttpGet]
        public async Task<IActionResult> Edit(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            ServiceJobFormViewModel model =
                new()
                {
                    ServiceJob = job
                };

            await LoadDropdownsAsync(
                model);

            return View(model);
        }

        // ============================================================
        // EDIT - POST
        // ============================================================

        [Authorize(Roles = "Admin,Sales")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ServiceJobFormViewModel model)
        {
            if (id !=
                model.ServiceJob.Id)
            {
                return BadRequest();
            }

            await ValidateJobFormAsync(
                model.ServiceJob);

            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync(
                    model);

                return View(model);
            }

            ServiceJobDto? oldJob =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (oldJob is null)
            {
                return NotFound();
            }

            string? oldTechnicianId =
                oldJob.TechnicianId;

            DateTime oldScheduledDate =
                oldJob.ScheduledDate;

            bool updated;

            try
            {
                updated =
                    await _serviceJobService
                        .UpdateAsync(
                            model.ServiceJob);
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                await LoadDropdownsAsync(
                    model);

                return View(model);
            }

            if (!updated)
            {
                return NotFound();
            }

            ServiceJobDto? newJob =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (newJob is null)
            {
                return NotFound();
            }

            await FillJobNotificationInformationAsync(
                oldJob);

            await FillJobNotificationInformationAsync(
                newJob);

            bool technicianChanged =
                oldTechnicianId !=
                newJob.TechnicianId;

            bool scheduledDateChanged =
                oldScheduledDate !=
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
                        oldScheduledDate);
            }

            TempData["SuccessMessage"] =
                "Service job updated successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // UPDATE STATUS - GET
        // ============================================================

        [Authorize(Roles = "Admin,Technician")]
        [HttpGet]
        public async Task<IActionResult> UpdateStatus(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            if (User.IsInRole("Technician"))
            {
                string? currentUserId =
                    _userManager
                        .GetUserId(User);

                if (job.TechnicianId !=
                    currentUserId)
                {
                    return Forbid();
                }
            }

            UpdateJobStatusViewModel model =
                new()
                {
                    Id =
                        job.Id,

                    Title =
                        job.Title,

                    NewStatus =
                        job.Status
                };

            return View(model);
        }

        // ============================================================
        // UPDATE STATUS - POST
        // ============================================================

        [Authorize(Roles = "Admin,Technician")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            UpdateJobStatusViewModel model)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(
                        model.Id);

            if (job is null)
            {
                return NotFound();
            }

            string? currentUserId =
                _userManager
                    .GetUserId(User);

            if (string.IsNullOrWhiteSpace(
                currentUserId))
            {
                return Challenge();
            }

            if (User.IsInRole("Technician") &&
                job.TechnicianId !=
                currentUserId)
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                model.Title =
                    job.Title;

                return View(model);
            }

            JobStatus oldStatus =
                job.Status;

            bool updated;

            try
            {
                updated =
    await _serviceJobService
        .UpdateStatusAsync(
            model.Id,
            model.NewStatus,
            currentUserId,
            null);
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                model.Title =
                    job.Title;

                return View(model);
            }

            if (!updated)
            {
                return NotFound();
            }

            if (oldStatus !=
                    JobStatus.Cancelled &&
                model.NewStatus ==
                    JobStatus.Cancelled)
            {
                await FillJobNotificationInformationAsync(
                    job);

                await _notificationService
                    .NotifyJobCancelledAsync(
                        job);
            }

            TempData["SuccessMessage"] =
                "Job status updated successfully.";

            if (User.IsInRole("Technician"))
            {
                return RedirectToAction(
                    nameof(MyJobs));
            }

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // MY JOBS
        // ============================================================

        [Authorize(Roles = "Technician")]
        public async Task<IActionResult> MyJobs()
        {
            string? technicianId =
                _userManager
                    .GetUserId(User);

            if (string.IsNullOrWhiteSpace(
                technicianId))
            {
                return Challenge();
            }

            List<ServiceJobDto> jobs =
                await _serviceJobService
                    .GetTechnicianJobsAsync(
                        technicianId);

            await AddTechnicianNamesAsync(
                jobs);

            return View(jobs);
        }

        // ============================================================
        // CANCEL
        // ============================================================

        [Authorize(Roles = "Sales")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            if (job.Status ==
                JobStatus.Cancelled)
            {
                TempData["ErrorMessage"] =
                    "This service job is already cancelled.";

                return RedirectToAction(
                    nameof(Index));
            }

            string? currentUserId =
                _userManager
                    .GetUserId(User);

            if (string.IsNullOrWhiteSpace(
                currentUserId))
            {
                return Challenge();
            }

            bool updated;

            try
            {
                updated =
                    await _serviceJobService
                        .UpdateStatusAsync(
                            id,
                            JobStatus.Cancelled,
                            currentUserId,
                            "Job cancelled.");
            }
            catch (BusinessException ex)
            {
                TempData["ErrorMessage"] =
                    ex.Message;

                return RedirectToAction(
                    nameof(Index));
            }

            if (!updated)
            {
                return NotFound();
            }

            await FillJobNotificationInformationAsync(
                job);

            await _notificationService
                .NotifyJobCancelledAsync(
                    job);

            TempData["SuccessMessage"] =
                "Service job cancelled successfully. " +
                "Assigned products were returned to stock.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // DELETE - GET
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(
            int id)
        {
            ServiceJobDto? job =
                await _serviceJobService
                    .GetByIdAsync(id);

            if (job is null)
            {
                return NotFound();
            }

            await AddTechnicianNameAsync(
                job);

            return View(job);
        }

        // ============================================================
        // DELETE - POST
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(
                int id)
        {
            bool deleted;

            try
            {
                deleted =
                    await _serviceJobService
                        .DeleteAsync(id);
            }
            catch (BusinessException ex)
            {
                TempData["ErrorMessage"] =
                    ex.Message;

                return RedirectToAction(
                    nameof(Index));
            }

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Service job deleted successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // DROPDOWNS
        // ============================================================

        private async Task LoadDropdownsAsync(
            ServiceJobFormViewModel model)
        {
            List<CustomerDto> customers =
                await _customerService
                    .GetAllAsync();

            List<ProductDto> products =
                await _productService
                    .GetAllAsync();

            List<ApplicationUser> technicians =
                await GetTechniciansAsync();

            model.Customers =
                customers
                    .Select(customer =>
                        new SelectListItem
                        {
                            Value =
                                customer.Id
                                    .ToString(),

                            Text =
                                customer.Name,

                            Selected =
                                customer.Id ==
                                model.ServiceJob
                                    .CustomerId
                        })
                    .ToList();

            model.Products =
                products
                    .Select(product =>
                        new SelectListItem
                        {
                            Value =
                                product.Id
                                    .ToString(),

                            Text =
                                $"{product.Name} " +
                                $"(Stock: {product.StockQuantity})"
                        })
                    .ToList();

            model.Technicians =
                technicians
                    .Select(technician =>
                        new SelectListItem
                        {
                            Value =
                                technician.Id,

                            Text =
                                technician.FullName,

                            Selected =
                                technician.Id ==
                                model.ServiceJob
                                    .TechnicianId
                        })
                    .ToList();
        }

        private async Task<List<ApplicationUser>>
            GetTechniciansAsync()
        {
            IList<ApplicationUser> technicians =
                await _userManager
                    .GetUsersInRoleAsync(
                        "Technician");

            return technicians
                .Where(technician =>
                    technician.IsActive)
                .OrderBy(technician =>
                    technician.FullName)
                .ToList();
        }

        // ============================================================
        // FORM VALIDATION
        // ============================================================

        private async Task ValidateJobFormAsync(
            ServiceJobDto job)
        {
            // --------------------------------------------------------
            // Scheduled date
            // --------------------------------------------------------

            if (job.ScheduledDate <
                DateTime.Now.AddMinutes(-1))
            {
                ModelState.AddModelError(
                    "ServiceJob.ScheduledDate",
                    "Scheduled date cannot be in the past.");
            }

            // --------------------------------------------------------
            // Warranty date
            // --------------------------------------------------------

            if (job.WarrantyExpirationDate.HasValue &&
                job.WarrantyExpirationDate
                    .Value.Date <
                DateTime.Today)
            {
                ModelState.AddModelError(
                    "ServiceJob.WarrantyExpirationDate",
                    "Warranty expiration date cannot be in the past.");
            }

            // --------------------------------------------------------
            // Customer
            // --------------------------------------------------------

            if (job.CustomerId > 0)
            {
                CustomerDto? customer =
                    await _customerService
                        .GetByIdAsync(
                            job.CustomerId);

                if (customer is null)
                {
                    ModelState.AddModelError(
                        "ServiceJob.CustomerId",
                        "The selected customer does not exist.");
                }
            }

            // --------------------------------------------------------
            // Products
            // --------------------------------------------------------

            if (job.Items is null ||
                !job.Items.Any())
            {
                ModelState.AddModelError(
                    "ServiceJob.Items",
                    "Please add at least one product to the job.");
            }
            else
            {
                bool duplicates =
                    job.Items
                        .Where(item =>
                            item.ProductId > 0)
                        .GroupBy(item =>
                            item.ProductId)
                        .Any(group =>
                            group.Count() > 1);

                if (duplicates)
                {
                    ModelState.AddModelError(
                        "ServiceJob.Items",
                        "The same product cannot be added more than once.");
                }

                foreach (JobItemDto item
                         in job.Items)
                {
                    if (item.ProductId <= 0)
                    {
                        ModelState.AddModelError(
                            "ServiceJob.Items",
                            "Please select a product.");

                        continue;
                    }

                    if (item.Quantity < 1)
                    {
                        ModelState.AddModelError(
                            "ServiceJob.Items",
                            "Quantity must be at least 1.");

                        continue;
                    }

                    ProductDto? product =
                        await _productService
                            .GetByIdAsync(
                                item.ProductId);

                    if (product is null)
                    {
                        ModelState.AddModelError(
                            "ServiceJob.Items",
                            "One of the selected products does not exist.");
                    }
                }
            }

            // --------------------------------------------------------
            // Technician
            // --------------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                job.TechnicianId))
            {
                ApplicationUser? technician =
                    await _userManager
                        .FindByIdAsync(
                            job.TechnicianId);

                if (technician is null ||
                    !technician.IsActive ||
                    !await _userManager
                        .IsInRoleAsync(
                            technician,
                            "Technician"))
                {
                    ModelState.AddModelError(
                        "ServiceJob.TechnicianId",
                        "The selected user is not an active technician.");
                }
            }
        }

        // ============================================================
        // TECHNICIAN NAMES
        // ============================================================

        private async Task AddTechnicianNamesAsync(
            IEnumerable<ServiceJobDto> jobs)
        {
            foreach (ServiceJobDto job
                     in jobs)
            {
                await AddTechnicianNameAsync(
                    job);
            }
        }

        private async Task AddTechnicianNameAsync(
            ServiceJobDto job)
        {
            if (string.IsNullOrWhiteSpace(
                job.TechnicianId))
            {
                job.TechnicianName =
                    "Not assigned";

                return;
            }

            ApplicationUser? technician =
                await _userManager
                    .FindByIdAsync(
                        job.TechnicianId);

            job.TechnicianName =
                technician?.FullName
                ?? "Unknown technician";
        }

        // ============================================================
        // EMAIL NOTIFICATION INFORMATION
        // ============================================================

        private async Task
            FillJobNotificationInformationAsync(
                ServiceJobDto job)
        {
            if (string.IsNullOrWhiteSpace(
                job.CustomerName))
            {
                CustomerDto? customer =
                    await _customerService
                        .GetByIdAsync(
                            job.CustomerId);

                job.CustomerName =
                    customer?.Name
                    ?? "Unknown customer";
            }

            if (job.Items is null)
            {
                return;
            }

            foreach (JobItemDto item
                     in job.Items)
            {
                if (!string.IsNullOrWhiteSpace(
                    item.ProductName))
                {
                    continue;
                }

                ProductDto? product =
                    await _productService
                        .GetByIdAsync(
                            item.ProductId);

                item.ProductName =
                    product?.Name
                    ?? "Unknown product";
            }
        }
    }
}