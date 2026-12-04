using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.SmsTemplate;

namespace SmsService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmsTemplatesController(ISmsTemplateService smsTemplateService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<SmsTemplateDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<SmsTemplateDTO>>> GetList(
            [FromQuery, Range(1, int.MaxValue)] int page = 1,
            [FromQuery, Range(1, 100)] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var result = await smsTemplateService.ListAsync(page, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SmsTemplateDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SmsTemplateDTO>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var smsTemplate = await smsTemplateService.GetByIdAsync(id, cancellationToken);
            return Ok(smsTemplate);
        }

        [HttpPost]
        [ProducesResponseType(typeof(SmsTemplateDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SmsTemplateDTO>> Create(
            [FromBody] SmsTemplateCreate request,
            CancellationToken cancellationToken)
        {
            var created = await smsTemplateService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(SmsTemplateDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SmsTemplateDTO>> Update(
            Guid id,
            [FromBody] SmsTemplateUpdate request,
            CancellationToken cancellationToken)
        {
            var updated = await smsTemplateService.UpdateAsync(id, request, cancellationToken);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            await smsTemplateService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
