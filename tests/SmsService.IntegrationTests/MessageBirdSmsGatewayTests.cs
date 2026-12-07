using System.Net;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using SmsService.Infrastructure.Messaging;

namespace SmsService.IntegrationTests
{
    public class MessageBirdSmsGatewayTests
    {
        [Fact]
        public async Task SendAsync_PostsSmsFormAndReadsProviderResponse()
        {
            var reference = Guid.NewGuid();
            const string body = "Rückfrage & Zahlung";
            const string providerResponse = """{"id":"bird-id","recipients":{"items":[{"status":"sent"}]}}""";

            using var client = CreateClient(async (request, cancellationToken) =>
            {
                Assert.Equal(HttpMethod.Post, request.Method);
                Assert.Equal("/messages", request.RequestUri?.AbsolutePath);
                Assert.Equal("AccessKey test-key", request.Headers.Authorization?.ToString());
                Assert.Equal("application/x-www-form-urlencoded", request.Content?.Headers.ContentType?.MediaType);

                var form = QueryHelpers.ParseQuery(await request.Content!.ReadAsStringAsync(cancellationToken));
                Assert.Equal("SmsService", form["originator"].ToString());
                Assert.Equal("491234567890", form["recipients"].ToString());
                Assert.Equal(reference.ToString("N"), form["reference"].ToString());
                Assert.Equal("auto", form["datacoding"].ToString());
                Assert.Equal(body, form["body"].ToString());

                return new HttpResponseMessage(HttpStatusCode.Created)
                {
                    Content = new StringContent(providerResponse)
                };
            });

            var response = await CreateGateway(client).SendAsync(reference, "+491234567890", body, default);

            Assert.True(response.Accepted);
            Assert.Equal("bird-id", response.MessageId);
            Assert.Equal("sent", response.Status);
            Assert.Equal(201, response.HttpStatusCode);
            Assert.Equal(providerResponse, response.ResponseJson);
        }

        [Theory]
        [InlineData(HttpStatusCode.BadRequest, "rejected")]
        [InlineData(HttpStatusCode.ServiceUnavailable, "unknown")]
        public async Task SendAsync_ClassifiesProviderErrors(HttpStatusCode statusCode, string expectedStatus)
        {
            const string providerResponse = """{"errors":[{"description":"Provider error"}]}""";
            using var client = CreateClient((_, _) => Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(providerResponse)
            }));

            var response = await CreateGateway(client).SendAsync(Guid.NewGuid(), "+491234567890", "Payment reminder", default);

            Assert.False(response.Accepted);
            Assert.Equal(expectedStatus, response.Status);
            Assert.Equal((int)statusCode, response.HttpStatusCode);
            Assert.Equal(providerResponse, response.ResponseJson);
        }

        private static HttpClient CreateClient(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) =>
            new(new StubHandler(send)) { BaseAddress = new Uri("https://rest.messagebird.test/") };

        private static MessageBirdSmsGateway CreateGateway(HttpClient client)
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["MessageBird:AccessKey"] = "test-key",
                ["MessageBird:Originator"] = "SmsService"
            }).Build();

            return new MessageBirdSmsGateway(client, configuration, NullLogger<MessageBirdSmsGateway>.Instance);
        }

        private sealed class StubHandler(
            Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
                send(request, cancellationToken);
        }
    }
}
