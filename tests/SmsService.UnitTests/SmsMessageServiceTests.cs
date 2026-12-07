using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Mappings;
using SmsService.Application.Models.SmsMessage;
using SmsService.Application.Services;
using SmsService.Domain.Entities;

namespace SmsService.UnitTests
{
    public class SmsMessageServiceTests
    {
        [Fact]
        public async Task SendAsync_FindsCustomerByIdAndSavesProviderResponse()
        {
            var fixture = new Fixture();
            var request = new SmsMessageSendRequest
            {
                CustomerId = fixture.Customer.Id,
                SmsTemplateId = fixture.Template.Id
            };

            var result = await fixture.Service.SendAsync(request, default);

            Assert.True(result.Accepted);
            Assert.Equal(fixture.Customer.Id, result.Message.CustomerId);
            Assert.Equal(fixture.Customer.PhoneNumber, result.Message.RecipientPhoneNumber);
            Assert.Equal("pending", fixture.StatusAtCreation);
            Assert.Equal(result.Message.Id, fixture.SentMessageId);
            Assert.Equal("provider-id", result.Message.ProviderMessageId);
            Assert.Equal("sent", result.Message.ProviderStatus);
            Assert.Equal("sent", fixture.SavedProviderStatus);
        }

        [Fact]
        public async Task SendAsync_ThrowsWhenCustomerDoesNotExist()
        {
            var fixture = new Fixture();
            var request = new SmsMessageSendRequest
            {
                CustomerId = Guid.NewGuid(),
                SmsTemplateId = fixture.Template.Id
            };

            await Assert.ThrowsAsync<ResourceNotFoundException>(() => fixture.Service.SendAsync(request, default));

            Assert.Null(fixture.StatusAtCreation);
            Assert.Null(fixture.SentMessageId);
        }

        [Fact]
        public async Task PreviewAsync_FindsCustomerByIdAndRendersTemplateWithoutSendingSms()
        {
            var fixture = new Fixture();
            var request = new SmsMessageRequest
            {
                CustomerId = fixture.Customer.Id,
                SmsTemplateId = fixture.Template.Id
            };

            var preview = await fixture.Service.PreviewAsync(request, default);

            Assert.Equal(fixture.Customer.PhoneNumber, preview.RecipientPhoneNumber);
            Assert.Equal("Anna, C-42: 1.234,50 due 05.01.2027", preview.Body);
            Assert.Null(fixture.StatusAtCreation);
            Assert.Null(fixture.SentMessageId);
        }

        [Fact]
        public async Task PreviewAsync_ThrowsWhenCustomerIdDoesNotExist()
        {
            var fixture = new Fixture();
            var request = new SmsMessageRequest
            {
                CustomerId = Guid.NewGuid(),
                SmsTemplateId = fixture.Template.Id
            };

            await Assert.ThrowsAsync<ResourceNotFoundException>(() => fixture.Service.PreviewAsync(request, default));
        }

        private sealed class Fixture : ICustomerRepository, ISmsTemplateRepository, ISmsMessageRepository, ISmsGateway
        {
            public Fixture()
            {
                var configuration = new MapperConfiguration(
                    config => config.AddProfile<SmsMessageMappingProfile>(), NullLoggerFactory.Instance);
                Service = new SmsMessageService(this, this, this, this, configuration.CreateMapper());
            }

            public Customer Customer { get; } = new()
            {
                CreditNumber = "C-42",
                PhoneNumber = "+491234567890",
                Name = "Anna",
                Amount = 1234.50m,
                DueDate = new DateOnly(2027, 1, 5)
            };

            public SmsTemplate Template { get; } = new()
            {
                Name = "Payment reminder",
                Body = "{Name}, {CreditNumber}: {Amount} due {DueDate}"
            };

            public SmsMessageService Service { get; }
            public string? StatusAtCreation { get; private set; }
            public Guid? SentMessageId { get; private set; }
            public string? SavedProviderStatus { get; private set; }

            public Task<Customer?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
                Task.FromResult<Customer?>(Customer.Id == id ? Customer : null);

            public Task<Customer?> FindByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken) =>
                throw new NotSupportedException();

            Task<SmsTemplate?> ISmsTemplateRepository.FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
                Task.FromResult<SmsTemplate?>(Template.Id == id ? Template : null);

            public Task CreateAsync(SmsMessage message, CancellationToken cancellationToken)
            {
                StatusAtCreation = message.ProviderStatus;
                return Task.CompletedTask;
            }

            public Task<bool> UpdateProviderResponseAsync(SmsMessage message, CancellationToken cancellationToken)
            {
                SavedProviderStatus = message.ProviderStatus;
                return Task.FromResult(true);
            }

            public Task<SmsGatewayResponse> SendAsync(
                Guid reference, string recipientPhoneNumber, string body, CancellationToken cancellationToken)
            {
                SentMessageId = reference;
                Assert.Equal(Customer.PhoneNumber, recipientPhoneNumber);
                Assert.Equal("Anna, C-42: 1.234,50 due 05.01.2027", body);
                return Task.FromResult(new SmsGatewayResponse(true, "sent", MessageId: "provider-id"));
            }

            Task<IReadOnlyList<Customer>> ICustomerRepository.ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
                throw new NotSupportedException();
            public Task<bool> CreateAsync(Customer customer, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) => throw new NotSupportedException();

            Task<IReadOnlyList<SmsTemplate>> ISmsTemplateRepository.ListAsync(int offset, int limit, CancellationToken cancellationToken) =>
                throw new NotSupportedException();
            public Task<bool> CreateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<bool> UpdateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken) => throw new NotSupportedException();

            Task<SmsMessage?> ISmsMessageRepository.FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
                throw new NotSupportedException();
            public Task<IReadOnlyList<SmsMessage>> ListByCustomerAsync(Guid customerId, int offset, int limit, CancellationToken cancellationToken) =>
                throw new NotSupportedException();
            public Task<bool> UpdateAsync(SmsMessage message, CancellationToken cancellationToken) => throw new NotSupportedException();
        }
    }
}
