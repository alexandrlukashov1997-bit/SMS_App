using SmsService.Domain.Entities;

namespace SmsService.Application.Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer?> FindByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken);
        Task<Customer?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<IReadOnlyList<Customer>> ListAsync(int offset, int limit, CancellationToken cancellationToken);
        Task<bool> CreateAsync(Customer customer, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
