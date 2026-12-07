using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.SmsMessage;

namespace SmsService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmsMessagesController(ISmsMessageService smsMessageService) : ControllerBase
    {
        [HttpGet("history")]
        [ProducesResponseType(typeof(PagedResult<SmsMessageDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PagedResult<SmsMessageDTO>>> GetHistory(
            [FromQuery, Required, StringLength(64)] string creditNumber,
            [FromQuery, Range(1, int.MaxValue)] int page = 1,
            [FromQuery, Range(1, 100)] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var messages = await smsMessageService.GetHistoryAsync(creditNumber, page, pageSize, cancellationToken);
            return Ok(messages);
        }

        [HttpPost("preview")]
        [ProducesResponseType(typeof(SmsMessagePreview), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SmsMessagePreview>> Preview(
            [FromBody] SmsMessageRequest request,
            CancellationToken cancellationToken)
        {
            var preview = await smsMessageService.PreviewAsync(request, cancellationToken);
            return Ok(preview);
        }

        [HttpPost("send")]
        [ProducesResponseType(typeof(SmsMessageDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(SmsMessageDTO), StatusCodes.Status502BadGateway)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<SmsMessageDTO>> Send(
            [FromBody] SmsMessageSendRequest request,
            CancellationToken cancellationToken)
        {
            var result = await smsMessageService.SendAsync(request, cancellationToken);
            return result.Accepted
                ? Ok(result.Message)
                : StatusCode(StatusCodes.Status502BadGateway, result.Message);
        }
    }
}
