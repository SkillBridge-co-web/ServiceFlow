using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(Roles = "Admin,Sales")]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // ============================================================
        // INDEX
        // Admin + Sales
        // ============================================================

        public async Task<IActionResult> Index(
            string? search,
            string? sortBy,
            bool descending = false,
            int pageNumber = 1,
            int pageSize = 10)
        {
            sortBy ??= "name";

            PagedResult<CategoryDto> categories =
                await _categoryService.GetPagedAsync(
                    search,
                    sortBy,
                    descending,
                    pageNumber,
                    pageSize);

            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;
            ViewBag.Descending = descending;

            return View(categories);
        }

        // ============================================================
        // DETAILS
        // Admin + Sales
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            CategoryDto? category =
                await _categoryService.GetByIdAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // ============================================================
        // CREATE - GET
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(
                new CategoryDto());
        }

        // ============================================================
        // CREATE - POST
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CategoryDto dto)
        {
            if (await _categoryService
                .NameExistsAsync(dto.Name))
            {
                ModelState.AddModelError(
                    nameof(dto.Name),
                    "A category with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _categoryService.CreateAsync(dto);

            TempData["SuccessMessage"] =
                "Category created successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // EDIT - GET
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            CategoryDto? category =
                await _categoryService.GetByIdAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // ============================================================
        // EDIT - POST
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CategoryDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (await _categoryService.NameExistsAsync(
                dto.Name,
                dto.Id))
            {
                ModelState.AddModelError(
                    nameof(dto.Name),
                    "A category with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            bool updated =
                await _categoryService.UpdateAsync(dto);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Category updated successfully.";

            return RedirectToAction(
                nameof(Index));
        }

        // ============================================================
        // DELETE - GET
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            CategoryDto? category =
                await _categoryService.GetByIdAsync(id);

            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // ============================================================
        // DELETE - POST
        // Admin only
        // ============================================================

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>
            DeleteConfirmed(int id)
        {
            bool deleted =
                await _categoryService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Category deleted successfully.";

            return RedirectToAction(
                nameof(Index));
        }
    }
}