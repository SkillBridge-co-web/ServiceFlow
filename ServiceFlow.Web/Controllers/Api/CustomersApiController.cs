using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using ServiceFlow.Business.DTOs;
using ServiceFlow.Business.Exceptions;
using ServiceFlow.Business.Services.Interfaces;

namespace ServiceFlow.Web.Controllers.Api
{
    [ApiController]
    [Route("api/customers")]
    [Authorize(Roles = "Admin,Sales")]
    public class CustomersApiController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersApiController(
            ICustomerService customerService)
        {
            _customerService = customerService;
        }


        // ============================================================
        // GET ALL
        // GET: /api/customers
        // ============================================================

        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> GetAll()
        {
            List<CustomerDto> customers =
                await _customerService.GetAllAsync();

            return Ok(customers);
        }


        // ============================================================
        // GET BY ID
        // GET: /api/customers/5
        // ============================================================

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(
            int id)
        {
            CustomerDto? customer =
                await _customerService.GetByIdAsync(id);

            if (customer is null)
            {
                return NotFound();
            }

            return Ok(customer);
        }


        // ============================================================
        // CREATE
        // POST: /api/customers
        // ============================================================

        [HttpPost]
        public async Task<IActionResult> Create(
            CustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                await _customerService.CreateAsync(dto);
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
                        "Customer created successfully."
                });
        }


        // ============================================================
        // UPDATE
        // PUT: /api/customers/5
        // ============================================================

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            CustomerDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(
                    new
                    {
                        message =
                            "The route ID does not match the customer ID."
                    });
            }

            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            try
            {
                bool updated =
                    await _customerService.UpdateAsync(dto);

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
        // DELETE: /api/customers/5
        // ============================================================

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(
            int id)
        {
            try
            {
                bool deleted =
                    await _customerService.DeleteAsync(id);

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