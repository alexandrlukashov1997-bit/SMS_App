using Microsoft.AspNetCore.Mvc;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.Customer;
using System.ComponentModel.DataAnnotations;

namespace SmsService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController(ICustomerService customerService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<CustomerDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<CustomerDTO>>> GetList(
            [FromQuery, Range(1, int.MaxValue)] int page = 1,
            [FromQuery, Range(1, 100)] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await customerService.ListAsync(page, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDTO>> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var customer = await customerService.GetByIdAsync(id, cancellationToken);
            return Ok(customer);
        }

        [HttpGet("by-credit/{creditNumber}")]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerDTO>> GetByCreditNumber(
            string creditNumber,
            CancellationToken cancellationToken)
        {
            var customer = await customerService.GetByCreditNumberAsync(creditNumber, cancellationToken);
            return Ok(customer);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<CustomerDTO>> Create(
            [FromBody] CustomerCreate request,
            CancellationToken cancellationToken)
        {
            var created = await customerService.CreateAsync(request, cancellationToken);

            return CreatedAtAction(
                nameof(GetByCreditNumber),
                new { creditNumber = created.CreditNumber },
                created);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(CustomerDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CustomerDTO>> Update(
            Guid id,
            [FromBody] CustomerUpdate request,
            CancellationToken cancellationToken)
        {
            var updated = await customerService.UpdateAsync(id, request, cancellationToken);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            await customerService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
