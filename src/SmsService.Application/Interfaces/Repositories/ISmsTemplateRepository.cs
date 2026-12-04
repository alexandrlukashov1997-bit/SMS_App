using SmsService.Domain.Entities;

namespace SmsService.Application.Interfaces.Repositories
{
    public interface ISmsTemplateRepository
    {
        Task<SmsTemplate?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<SmsTemplate>> ListAsync(int offset, int limit, CancellationToken cancellationToken);
        Task<bool> CreateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
