namespace SmsService.Application.Interfaces.Services
{
    public interface ISmsGateway
    {
        Task<SmsGatewayResponse> SendAsync(
            Guid reference, string recipientPhoneNumber, string body, CancellationToken cancellationToken);
    }

    public sealed record SmsGatewayResponse(
        bool Accepted,
        string Status,
        string? StatusReason = null,
        string? MessageId = null,
        int? StatusErrorCode = null,
        DateTimeOffset? StatusAt = null,
        int? HttpStatusCode = null,
        string? ResponseJson = null);
}
