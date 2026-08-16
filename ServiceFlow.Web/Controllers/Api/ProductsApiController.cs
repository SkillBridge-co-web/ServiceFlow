using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Services.Interfaces;

namespace ServiceFlow.Web.Controllers.Api
{
    [ApiController]
    [Route("api/products")]
    [Authorize(Roles = "Admin,Sales")]
    public class ProductsApiController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsApiController(
            IProductService productService)
        {
            _productService = productService;
        }

        // ============================================================
        // GET ALL
        // GET: /api/products
        // ============================================================

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll()
        {
            List<ProductDto> products =
                await _productService.GetAllAsync();

            return Ok(products);
        }


        // ============================================================
        // GET BY ID
        // GET: /api/products/5
        // ============================================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(
            int id)
        {
            ProductDto? product =
                await _productService.GetByIdAsync(id);

            if (product is null)
            {
                return NotFound();
            }

            return Ok(product);
        }


        // ============================================================
        // CREATE
        // POST: /api/products
        // ============================================================

        [HttpPost]
        public async Task<ActionResult<ProductDto>> Create(
            ProductDto dto)
        {
            if (await _productService
                .SerialNumberExistsAsync(dto.SerialNumber))
            {
                ModelState.AddModelError(
                    nameof(dto.SerialNumber),
                    "A product with this serial number already exists.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                await _productService.CreateAsync(dto);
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
                    message = "Product created successfully."
                });
        }


        // ============================================================
        // UPDATE
        // PUT: /api/products/5
        // ============================================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            ProductDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The route ID does not match the product ID."
                    });
            }

            if (await _productService
                .SerialNumberExistsAsync(
                    dto.SerialNumber,
                    dto.Id))
            {
                ModelState.AddModelError(
                    nameof(dto.SerialNumber),
                    "A product with this serial number already exists.");
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                bool updated =
                    await _productService.UpdateAsync(dto);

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

            return NoContent();
        }


        // ============================================================
        // DELETE
        // DELETE: /api/products/5
        // ============================================================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {
            try
            {
                bool deleted =
                    await _productService.DeleteAsync(id);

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
    }
}