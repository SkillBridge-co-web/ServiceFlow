using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Services.Interfaces;

namespace ServiceFlow.Web.Controllers.Api
{
    [ApiController]
    [Route("api/categories")]
    [Authorize(Roles = "Admin,Sales")]
    public class CategoriesApiController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesApiController(
            ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CategoryDto>>> GetAll(
            [FromQuery] string? search)
        {
            return Ok(
                await _categoryService.SearchAsync(search));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            CategoryDto? category =
                await _categoryService.GetByIdAsync(id);

            return category is null
                ? NotFound(new
                {
                    message = "Category was not found."
                })
                : Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CategoryDto dto)
        {
            if (await _categoryService.NameExistsAsync(dto.Name))
            {
                ModelState.AddModelError(
                    nameof(dto.Name),
                    "A category with this name already exists.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            await _categoryService.CreateAsync(dto);

            return StatusCode(
                StatusCodes.Status201Created,
                dto);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] CategoryDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new
                {
                    message =
                        "The route ID does not match the category ID."
                });
            }

            if (await _categoryService.NameExistsAsync(
                dto.Name,
                dto.Id))
            {
                ModelState.AddModelError(
                    nameof(dto.Name),
                    "A category with this name already exists.");

                return ValidationProblem(ModelState);
            }

            bool updated =
                await _categoryService.UpdateAsync(dto);

            return updated
                ? NoContent()
                : NotFound(new
                {
                    message = "Category was not found."
                });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool deleted =
                await _categoryService.DeleteAsync(id);

            return deleted
                ? NoContent()
                : NotFound(new
                {
                    message = "Category was not found."
                });
        }
    }
}