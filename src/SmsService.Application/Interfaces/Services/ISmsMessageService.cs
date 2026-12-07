using SmsService.Application.Models;
using SmsService.Application.Models.SmsMessage;

namespace SmsService.Application.Interfaces.Services
{
    public interface ISmsMessageService
    {
        Task<SmsMessagePreview> PreviewAsync(SmsMessageRequest request, CancellationToken cancellationToken);
        Task<SmsMessageSendResult> SendAsync(SmsMessageSendRequest request, CancellationToken cancellationToken);
        Task<SmsMessageDTO> UpdateAsync(Guid id, SmsGatewayResponse request, CancellationToken cancellationToken);
        Task<PagedResult<SmsMessageDTO>> GetHistoryAsync(string creditNumber, int page, int pageSize, CancellationToken cancellationToken);
    }
}
