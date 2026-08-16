using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Data.Identity;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(
        Roles = "Admin,Sales,Technician")]
    public class DashboardController : Controller
    {
        private readonly IDashboardService
            _dashboardService;

        private readonly UserManager<ApplicationUser>
            _userManager;

        public DashboardController(
            IDashboardService dashboardService,
            UserManager<ApplicationUser> userManager)
        {
            _dashboardService =
                dashboardService;

            _userManager =
                userManager;
        }

        public async Task<IActionResult> Index()
        {
            DashboardDto model;

            // ========================================================
            // TECHNICIAN
            // ========================================================

            if (User.IsInRole("Technician"))
            {
                string? technicianId =
                    _userManager.GetUserId(User);

                if (string.IsNullOrWhiteSpace(
                    technicianId))
                {
                    return Challenge();
                }

                model =
                    await _dashboardService
                        .GetTechnicianDashboardAsync(
                            technicianId);

                model.CurrentRole =
                    "Technician";

                return View(model);
            }

            // ========================================================
            // ADMIN / SALES
            // ========================================================

            model =
                await _dashboardService
                    .GetDashboardAsync();

            if (User.IsInRole("Admin"))
            {
                model.CurrentRole =
                    "Admin";

                IList<ApplicationUser> technicians =
                    await _userManager
                        .GetUsersInRoleAsync(
                            "Technician");

                model.TechnicianCount =
                    technicians.Count(user =>
                        user.IsActive);
            }
            else
            {
                model.CurrentRole =
                    "Sales";
            }

            return View(model);
        }
    }
}