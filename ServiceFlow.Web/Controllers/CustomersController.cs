using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;

namespace ServiceFlow.Web.Controllers
{
    [Authorize(Roles = "Admin,Sales")]
    public class CustomersController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(
     string? search,
     string? sortBy,
     bool descending = false,
     int pageNumber = 1,
     int pageSize = 10)
        {
            PagedResult<CustomerDto> result =
                await _customerService.GetPagedAsync(
                    search,
                    sortBy,
                    descending,
                    pageNumber,
                    pageSize);

            ViewBag.Search = search;
            ViewBag.SortBy = sortBy;
            ViewBag.Descending = descending;

            return View(result);
        }
        public async Task<IActionResult> Details(int id)
        {
            CustomerDto? customer =
                await _customerService.GetByIdAsync(id);

            if (customer is null)
            {
                return NotFound();
            }

            return View(customer);
        }

        public IActionResult Create()
        {
            return View(new CustomerDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            await _customerService.CreateAsync(dto);

            TempData["SuccessMessage"] =
                "Customer created successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            CustomerDto? customer =
                await _customerService.GetByIdAsync(id);

            if (customer is null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            bool updated =
                await _customerService.UpdateAsync(dto);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Customer updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            CustomerDto? customer =
                await _customerService.GetByIdAsync(id);

            if (customer is null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted =
                await _customerService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Customer deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}