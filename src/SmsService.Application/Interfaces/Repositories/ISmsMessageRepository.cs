using SmsService.Domain.Entities;

namespace SmsService.Application.Interfaces.Repositories
{
    public interface ISmsMessageRepository
    {
        Task<SmsMessage?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<SmsMessage>> ListByCustomerAsync(Guid customerId, int offset, int limit, CancellationToken cancellationToken);
        Task CreateAsync(SmsMessage message, CancellationToken cancellationToken);
        Task<bool> UpdateProviderResponseAsync(SmsMessage message, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(SmsMessage message, CancellationToken cancellationToken);
    }
}
