using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SmsService.Application.Interfaces.Services;

namespace SmsService.Infrastructure.Messaging
{
    public sealed class MessageBirdSmsGateway(
        HttpClient client,
        IConfiguration configuration,
        ILogger<MessageBirdSmsGateway> logger) : ISmsGateway
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        public async Task<SmsGatewayResponse> SendAsync(
            Guid reference, string recipientPhoneNumber, string body, CancellationToken cancellationToken)
        {
            var accessKey = configuration["MessageBird:AccessKey"]?.Trim();
            var originator = configuration["MessageBird:Originator"]?.Trim();
            if (string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(originator))
            {
                return new SmsGatewayResponse(false, "not_configured", "MessageBird configuration is missing.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Post, "messages");
            request.Headers.Authorization = new AuthenticationHeaderValue("AccessKey", accessKey);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["originator"] = originator,
                ["recipients"] = recipientPhoneNumber.TrimStart('+'),
                ["body"] = body,
                ["reference"] = reference.ToString("N"),
                ["datacoding"] = "auto"
            });

            try
            {
                using var response = await client.SendAsync(request, cancellationToken);
                var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
                return ReadResponse(response, responseBody);
            }
            catch (HttpRequestException exception)
            {
                logger.LogWarning(exception, "MessageBird request failed for SMS {MessageId}.", reference);
                return new SmsGatewayResponse(false, "unknown", "MessageBird did not confirm the send attempt.");
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning("MessageBird request timed out for SMS {MessageId}.", reference);
                return new SmsGatewayResponse(false, "unknown", "MessageBird request timed out.");
            }
        }

        private static SmsGatewayResponse ReadResponse(HttpResponseMessage response, string body)
        {
            var statusCode = (int)response.StatusCode;
            string responseJson;
            MessageBirdResponse? message = null;
            try
            {
                var json = JsonSerializer.Deserialize<JsonElement>(body);
                responseJson = json.GetRawText();
                if (response.IsSuccessStatusCode)
                {
                    message = json.Deserialize<MessageBirdResponse>(JsonOptions);
                }
            }
            catch (JsonException)
            {
                responseJson = JsonSerializer.Serialize(new { body });
            }

            if (!response.IsSuccessStatusCode)
            {
                var rejected = statusCode is >= 400 and < 500 && response.StatusCode != HttpStatusCode.RequestTimeout;
                return new SmsGatewayResponse(
                    false, rejected ? "rejected" : "unknown",
                    rejected ? "MessageBird rejected the request." : "MessageBird did not confirm the send attempt.",
                    HttpStatusCode: statusCode, ResponseJson: responseJson);
            }

            if (string.IsNullOrWhiteSpace(message?.Id))
            {
                return new SmsGatewayResponse(
                    false, "unknown", "MessageBird returned no message ID.",
                    HttpStatusCode: statusCode, ResponseJson: responseJson);
            }

            var recipient = message.Recipients?.Items?.FirstOrDefault();
            return new SmsGatewayResponse(
                true, recipient?.Status ?? "accepted", recipient?.StatusReason, message.Id,
                recipient?.StatusErrorCode, recipient?.StatusDatetime, statusCode, responseJson);
        }

        private class MessageBirdResponse
        {
            public string? Id { get; init; }
            public MessageBirdRecipients? Recipients { get; init; }
        }

        private class MessageBirdRecipients
        {
            public MessageBirdRecipient[]? Items { get; init; }
        }

        private class MessageBirdRecipient
        {
            public string? Status { get; init; }
            public string? StatusReason { get; init; }
            public int? StatusErrorCode { get; init; }
            public DateTimeOffset? StatusDatetime { get; init; }
        }
    }
}
