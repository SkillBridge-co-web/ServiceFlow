using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Data.Data;
using ServiceFlow.Data.Identity;
using ServiceFlow.Web.ViewModels.Users;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        // ============================================================
        // INDEX
        // Search + Sorting + Pagination
        // ============================================================

        public async Task<IActionResult> Index(
            string? search,
            string? sortBy,
            bool descending = false,
            int pageNumber = 1,
            int pageSize = 10)
        {
            pageNumber = Math.Max(
                pageNumber,
                1);

            pageSize = pageSize switch
            {
                < 5 => 5,
                > 100 => 100,
                _ => pageSize
            };

            sortBy ??= "name";

            IQueryable<UserDto> query =
                from user in _context.Users.AsNoTracking()

                join userRole
                    in _context.UserRoles.AsNoTracking()
                    on user.Id equals userRole.UserId
                    into userRoleGroup

                from userRole
                    in userRoleGroup.DefaultIfEmpty()

                join role
                    in _context.Roles.AsNoTracking()
                    on userRole.RoleId equals role.Id
                    into roleGroup

                from role
                    in roleGroup.DefaultIfEmpty()

                select new UserDto
                {
                    Id = user.Id,

                    FullName =
                        user.FullName,

                    Email =
                        user.Email ?? string.Empty,

                    Specialization =
                        user.Specialization,

                    Role =
                        role != null &&
                        role.Name != null
                            ? role.Name
                            : "No role",

                    IsActive =
                        user.IsActive
                };

            // ========================================================
            // SEARCH
            // ========================================================

            if (!string.IsNullOrWhiteSpace(search))
            {
                string searchText =
                    search.Trim();

                query = query.Where(user =>
                    user.FullName.Contains(searchText) ||
                    user.Email.Contains(searchText));
            }

            // ========================================================
            // SORTING
            // ========================================================

            query =
                sortBy.ToLower() switch
                {
                    "email" => descending
                        ? query.OrderByDescending(
                            user => user.Email)
                        : query.OrderBy(
                            user => user.Email),

                    "role" => descending
                        ? query.OrderByDescending(
                            user => user.Role)
                        : query.OrderBy(
                            user => user.Role),

                    "specialization" => descending
                        ? query.OrderByDescending(
                            user => user.Specialization)
                        : query.OrderBy(
                            user => user.Specialization),

                    "status" => descending
                        ? query.OrderByDescending(
                            user => user.IsActive)
                        : query.OrderBy(
                            user => user.IsActive),

                    _ => descending
                        ? query.OrderByDescending(
                            user => user.FullName)
                        : query.OrderBy(
                            user => user.FullName)
                };

            // ========================================================
            // PAGINATION
            // ========================================================

            int totalItems =
                await query.CountAsync();

            List<UserDto> items =
                await query
                    .Skip(
                        (pageNumber - 1) *
                        pageSize)
                    .Take(pageSize)
                    .ToListAsync();

            PagedResult<UserDto> model =
                new()
                {
                    Items = items,
                    CurrentPage = pageNumber,
                    PageSize = pageSize,
                    TotalItems = totalItems
                };

            ViewBag.Search =
                search;

            ViewBag.SortBy =
                sortBy;

            ViewBag.Descending =
                descending;

            return View(model);
        }

        // ============================================================
        // CREATE - GET
        // ============================================================

        [HttpGet]
        public IActionResult Create()
        {
            return View(
                new CreateUserViewModel());
        }

        // ============================================================
        // CREATE - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateUserViewModel model)
        {
            if (model.Role != "Sales" &&
                model.Role != "Technician")
            {
                ModelState.AddModelError(
                    nameof(model.Role),
                    "Please select Sales or Technician.");
            }

            ApplicationUser? existingUser =
                await _userManager.FindByEmailAsync(
                    model.Email);

            if (existingUser is not null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "An account with this email already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser user = new()
            {
                FullName =
                    model.FullName.Trim(),

                UserName =
                    model.Email.Trim(),

                Email =
                    model.Email.Trim(),

                EmailConfirmed =
                    true,

                IsActive =
                    model.IsActive,

                Specialization =
                    string.IsNullOrWhiteSpace(
                        model.Specialization)
                        ? null
                        : model.Specialization.Trim()
            };

            IdentityResult createResult =
                await _userManager.CreateAsync(
                    user,
                    model.Password);

            if (!createResult.Succeeded)
            {
                AddIdentityErrors(
                    createResult);

                return View(model);
            }

            IdentityResult roleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    model.Role);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(
                    user);

                AddIdentityErrors(
                    roleResult);

                return View(model);
            }

            TempData["SuccessMessage"] =
                $"{model.Role} account created successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // DETAILS
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Details(
            string id)
        {
            ApplicationUser? user =
                await _userManager.FindByIdAsync(
                    id);

            if (user is null)
            {
                return NotFound();
            }

            IList<string> roles =
                await _userManager.GetRolesAsync(
                    user);

            UserDto model = new()
            {
                Id =
                    user.Id,

                FullName =
                    user.FullName,

                Email =
                    user.Email
                    ?? string.Empty,

                Specialization =
                    user.Specialization,

                Role =
                    roles.FirstOrDefault()
                    ?? "No role",

                IsActive =
                    user.IsActive
            };

            return View(model);
        }

        // ============================================================
        // EDIT - GET
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Edit(
            string id)
        {
            ApplicationUser? user =
                await _userManager.FindByIdAsync(
                    id);

            if (user is null)
            {
                return NotFound();
            }

            IList<string> roles =
                await _userManager.GetRolesAsync(
                    user);

            string role =
                roles.FirstOrDefault()
                ?? string.Empty;

            EditUserViewModel model = new()
            {
                Id =
                    user.Id,

                FullName =
                    user.FullName,

                Email =
                    user.Email
                    ?? string.Empty,

                Role =
                    role,

                Specialization =
                    user.Specialization,

                IsActive =
                    user.IsActive
            };

            return View(model);
        }

        // ============================================================
        // EDIT - POST
        // ============================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            string id,
            EditUserViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (model.Role != "Admin" &&
                model.Role != "Sales" &&
                model.Role != "Technician")
            {
                ModelState.AddModelError(
                    nameof(model.Role),
                    "Please select a valid role.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ApplicationUser? user =
                await _userManager.FindByIdAsync(
                    id);

            if (user is null)
            {
                return NotFound();
            }

            IList<string> currentRoles =
                await _userManager.GetRolesAsync(
                    user);

            // ========================================================
            // PROTECT CURRENTLY LOGGED-IN ADMIN
            // ========================================================

            string? currentLoggedInUserId =
                _userManager.GetUserId(User);

            if (user.Id == currentLoggedInUserId &&
                currentRoles.Contains("Admin") &&
                model.Role != "Admin")
            {
                ModelState.AddModelError(
                    nameof(model.Role),
                    "You cannot remove the Admin role from the account you are currently using.");

                return View(model);
            }

            // Do not allow current account to be deactivated.
            if (user.Id == currentLoggedInUserId &&
                !model.IsActive)
            {
                ModelState.AddModelError(
                    nameof(model.IsActive),
                    "You cannot deactivate the account you are currently using.");

                return View(model);
            }

            // ========================================================
            // EMAIL DUPLICATE CHECK
            // ========================================================

            ApplicationUser? emailOwner =
                await _userManager.FindByEmailAsync(
                    model.Email);

            if (emailOwner is not null &&
                emailOwner.Id != user.Id)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Another account already uses this email.");

                return View(model);
            }

            // ========================================================
            // UPDATE USER INFORMATION
            // ========================================================

            user.FullName =
                model.FullName.Trim();

            user.Email =
                model.Email.Trim();

            user.UserName =
                model.Email.Trim();

            user.IsActive =
                model.IsActive;

            user.Specialization =
                string.IsNullOrWhiteSpace(
                    model.Specialization)
                    ? null
                    : model.Specialization.Trim();

            IdentityResult updateResult =
                await _userManager.UpdateAsync(
                    user);

            if (!updateResult.Succeeded)
            {
                AddIdentityErrors(
                    updateResult);

                return View(model);
            }

            // ========================================================
            // UPDATE ROLE
            // ========================================================

            string? currentRole =
                currentRoles.FirstOrDefault();

            if (currentRole != model.Role)
            {
                if (currentRoles.Any())
                {
                    IdentityResult removeResult =
                        await _userManager
                            .RemoveFromRolesAsync(
                                user,
                                currentRoles);

                    if (!removeResult.Succeeded)
                    {
                        AddIdentityErrors(
                            removeResult);

                        return View(model);
                    }
                }

                IdentityResult addResult =
                    await _userManager.AddToRoleAsync(
                        user,
                        model.Role);

                if (!addResult.Succeeded)
                {
                    AddIdentityErrors(
                        addResult);

                    return View(model);
                }
            }

            TempData["SuccessMessage"] =
                "User updated successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // DELETE - GET
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Delete(
            string id)
        {
            string? currentUserId =
                _userManager.GetUserId(User);

            if (id == currentUserId)
            {
                TempData["ErrorMessage"] =
                    "You cannot delete the account you are currently using.";

                return RedirectToAction(
                    nameof(Index));
            }

            ApplicationUser? user =
                await _userManager.FindByIdAsync(
                    id);

            if (user is null)
            {
                return NotFound();
            }

            IList<string> roles =
                await _userManager.GetRolesAsync(
                    user);

            string role =
                roles.FirstOrDefault()
                ?? "No role";

            if (role == "Admin")
            {
                IList<ApplicationUser> admins =
                    await _userManager
                        .GetUsersInRoleAsync(
                            "Admin");

                if (admins.Count <= 1)
                {
                    TempData["ErrorMessage"] =
                        "The last Admin account cannot be deleted.";

                    return RedirectToAction(
                        nameof(Index));
                }
            }

            UserDto model = new()
            {
                Id =
                    user.Id,

                FullName =
                    user.FullName,

                Email =
                    user.Email
                    ?? string.Empty,

                Specialization =
                    user.Specialization,

                Role =
                    role,

                IsActive =
                    user.IsActive
            };

            return View(model);
        }

        // ============================================================
        // DELETE - POST
        // ============================================================

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(
                string id)
        {
            string? currentUserId =
                _userManager.GetUserId(User);

            if (id == currentUserId)
            {
                TempData["ErrorMessage"] =
                    "You cannot delete the account you are currently using.";

                return RedirectToAction(
                    nameof(Index));
            }

            ApplicationUser? user =
                await _userManager.FindByIdAsync(
                    id);

            if (user is null)
            {
                return NotFound();
            }

            IList<string> roles =
                await _userManager.GetRolesAsync(
                    user);

            if (roles.Contains("Admin"))
            {
                IList<ApplicationUser> admins =
                    await _userManager
                        .GetUsersInRoleAsync(
                            "Admin");

                if (admins.Count <= 1)
                {
                    TempData["ErrorMessage"] =
                        "The last Admin account cannot be deleted.";

                    return RedirectToAction(
                        nameof(Index));
                }
            }

            IdentityResult result =
                await _userManager.DeleteAsync(
                    user);

            if (!result.Succeeded)
            {
                string errors =
                    string.Join(
                        ", ",
                        result.Errors.Select(
                            error => error.Description));

                TempData["ErrorMessage"] =
                    $"The user could not be deleted: {errors}";

                return RedirectToAction(
                    nameof(Index));
            }

            TempData["SuccessMessage"] =
                "User deleted successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // IDENTITY ERROR HELPER
        // ============================================================

        private void AddIdentityErrors(
            IdentityResult result)
        {
            foreach (IdentityError error
                     in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }
        }
    }
}