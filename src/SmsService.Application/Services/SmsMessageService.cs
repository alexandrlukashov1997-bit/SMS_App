using System.Globalization;
using System.Text.RegularExpressions;
using AutoMapper;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.SmsMessage;
using SmsService.Domain.Entities;

namespace SmsService.Application.Services
{
    public class SmsMessageService(
        ISmsMessageRepository repository,
        ICustomerRepository customers,
        ISmsTemplateRepository templates,
        ISmsGateway gateway,
        IMapper mapper) : ISmsMessageService
    {
        private static readonly CultureInfo GermanCulture = CultureInfo.GetCultureInfo("de-DE");
        private static readonly Regex Placeholder = new(@"\{([a-zA-Z]+)\}", RegexOptions.CultureInvariant);

        public async Task<SmsMessagePreview> PreviewAsync(SmsMessageRequest request, CancellationToken cancellationToken)
        {
            var customer = await FindCustomerAsync(request.CreditNumber, cancellationToken);
            var message = await PrepareMessageAsync(customer, request.SmsTemplateId, cancellationToken);
            return new SmsMessagePreview(message.RecipientPhoneNumber, message.Body);
        }

        public async Task<SmsMessageSendResult> SendAsync(SmsMessageSendRequest request, CancellationToken cancellationToken)
        {
            var customer = await customers.FindByIdAsync(request.CustomerId, cancellationToken)
                ?? throw new ResourceNotFoundException("Customer was not found.");
            var message = await PrepareMessageAsync(customer, request.SmsTemplateId, cancellationToken);
            message.ProviderStatus = "pending";
            await repository.CreateAsync(message, cancellationToken);

            var response = await gateway.SendAsync(
                message.Id, message.RecipientPhoneNumber, message.Body, CancellationToken.None);
            message.ProviderMessageId = response.MessageId;
            message.ProviderStatus = response.Status;
            message.ProviderStatusReason = response.StatusReason;
            message.ProviderStatusErrorCode = response.StatusErrorCode;
            message.ProviderStatusAt = response.StatusAt;
            message.ProviderHttpStatusCode = response.HttpStatusCode;
            message.ProviderResponseJson = response.ResponseJson;

            if (!await repository.UpdateProviderResponseAsync(message, CancellationToken.None))
            {
                throw new ResourceNotFoundException("SMS message was not found.");
            }

            return new SmsMessageSendResult(response.Accepted, mapper.Map<SmsMessageDTO>(message));
        }

        public async Task<SmsMessageDTO> UpdateAsync(Guid id, SmsGatewayResponse request, CancellationToken cancellationToken)
        {
            var message = await repository.FindByIdAsync(id, cancellationToken);
            if (message is null)
            {
                throw new ResourceNotFoundException("SMS message was not found.");
            }

            mapper.Map(request, message);

            var updated = await repository.UpdateAsync(message, cancellationToken);
            if (!updated)
            {
                throw new ResourceNotFoundException("SMS message was not found.");
            }

            return mapper.Map<SmsMessageDTO>(message);
        }

        public async Task<PagedResult<SmsMessageDTO>> GetHistoryAsync(
            string creditNumber, int page, int pageSize, CancellationToken cancellationToken)
        {
            var customer = await FindCustomerAsync(creditNumber, cancellationToken);
            var messages = await repository.ListByCustomerAsync(
                customer.Id, (page - 1) * pageSize, pageSize + 1, cancellationToken);
            return new PagedResult<SmsMessageDTO>
            {
                Items = mapper.Map<SmsMessageDTO[]>(messages.Take(pageSize)),
                Page = page,
                PageSize = pageSize,
                HasNextPage = messages.Count > pageSize
            };
        }

        private async Task<SmsMessage> PrepareMessageAsync(Customer customer, Guid smsTemplateId, CancellationToken cancellationToken)
        {
            var template = await templates.FindByIdAsync(smsTemplateId, cancellationToken)
                ?? throw new ResourceNotFoundException("SMS template was not found.");

            return new SmsMessage
            {
                CustomerId = customer.Id,
                SmsTemplateId = template.Id,
                RecipientPhoneNumber = customer.PhoneNumber,
                Body = RenderBody(template.Body, customer)
            };
        }

        private async Task<Customer> FindCustomerAsync(string creditNumber, CancellationToken cancellationToken)
        {
            return await customers.FindByCreditNumberAsync(creditNumber, cancellationToken)
                ?? throw new ResourceNotFoundException("Customer was not found.");
        }

        private static string RenderBody(string body, Customer customer)
        {
            return Placeholder.Replace(body, match => match.Groups[1].Value.ToUpperInvariant() switch
            {
                "CREDITNUMBER" => customer.CreditNumber,
                "NAME" => customer.Name,
                "AMOUNT" => customer.Amount.ToString("N2", GermanCulture),
                "DUEDATE" => customer.DueDate.ToString("dd.MM.yyyy", GermanCulture),
                _ => match.Value
            });
        }
    }
}
