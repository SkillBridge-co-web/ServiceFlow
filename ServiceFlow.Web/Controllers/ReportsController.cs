using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QuestPDF.Fluent;
using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Identity;
using ServiceFlow.Domain.Enums;
using ServiceFlow.Web.Documents;
using ServiceFlow.Web.ViewModels.Reports;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(Roles = "Admin,Sales")]
    public class ReportsController : Controller
    {
        private readonly IReportService _reportService;
        private readonly ICustomerService _customerService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(
            IReportService reportService,
            ICustomerService customerService,
            ICategoryService categoryService,
            UserManager<ApplicationUser> userManager)
        {
            _reportService = reportService;
            _customerService = customerService;
            _categoryService = categoryService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(
            DateTime? fromDate,
            DateTime? toDate,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            int? customerId,
            int? categoryId)
        {
            ServiceJobReportDto report =
                await _reportService
                    .GetServiceJobReportAsync(
                        fromDate,
                        toDate,
                        status,
                        priority,
                        technicianId,
                        customerId,
                        categoryId);

            await AddTechnicianNamesAsync(
                report.Jobs);

            ServiceJobReportViewModel model =
                new()
                {
                    Report = report
                };

            await LoadDropdownsAsync(model);

            return View(model);
        }

        private async Task LoadDropdownsAsync(
            ServiceJobReportViewModel model)
        {
            IList<ApplicationUser> technicianUsers =
                await _userManager
                    .GetUsersInRoleAsync(
                        "Technician");

            List<CustomerDto> customers =
                await _customerService
                    .GetAllAsync();

            List<CategoryDto> categories =
                await _categoryService
                    .GetAllAsync();

            model.Technicians =
                technicianUsers
                    .Where(user =>
                        user.IsActive)
                    .OrderBy(user =>
                        user.FullName)
                    .Select(user =>
                        new SelectListItem
                        {
                            Value =
                                user.Id,

                            Text =
                                user.FullName,

                            Selected =
                                user.Id ==
                                model.Report
                                    .TechnicianId
                        });

            model.Customers =
                customers.Select(customer =>
                    new SelectListItem
                    {
                        Value =
                            customer.Id.ToString(),

                        Text =
                            customer.Name,

                        Selected =
                            customer.Id ==
                            model.Report.CustomerId
                    });

            model.Categories =
                categories.Select(category =>
                    new SelectListItem
                    {
                        Value =
                            category.Id.ToString(),

                        Text =
                            category.Name,

                        Selected =
                            category.Id ==
                            model.Report.CategoryId
                    });
        }

        private async Task AddTechnicianNamesAsync(
            IEnumerable<ServiceJobDto> jobs)
        {
            IList<ApplicationUser> technicians =
                await _userManager
                    .GetUsersInRoleAsync(
                        "Technician");

            Dictionary<string, string> technicianNames =
                technicians
                    .ToDictionary(
                        technician =>
                            technician.Id,

                        technician =>
                            technician.FullName);

            foreach (ServiceJobDto job in jobs)
            {
                if (string.IsNullOrWhiteSpace(
                    job.TechnicianId))
                {
                    job.TechnicianName =
                        "Not assigned";

                    continue;
                }

                job.TechnicianName =
                    technicianNames.TryGetValue(
                        job.TechnicianId,
                        out string? name)

                        ? name
                        : "Unknown technician";
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportPdf(
            DateTime? fromDate,
            DateTime? toDate,
            JobStatus? status,
            JobPriority? priority,
            string? technicianId,
            int? customerId,
            int? categoryId)
        {
            ServiceJobReportDto report =
                await _reportService
                    .GetServiceJobReportAsync(
                        fromDate,
                        toDate,
                        status,
                        priority,
                        technicianId,
                        customerId,
                        categoryId);

            await AddTechnicianNamesAsync(
                report.Jobs);

            ServiceJobReportPdfDocument document =
                new(report);

            byte[] pdfBytes =
                document.GeneratePdf();

            string fileName =
                $"ServiceJobReport_" +
                $"{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            return File(
                pdfBytes,
                "application/pdf",
                fileName);
        }
    }
}
