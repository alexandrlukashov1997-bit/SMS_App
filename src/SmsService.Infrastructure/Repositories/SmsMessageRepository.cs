using Microsoft.EntityFrameworkCore;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Domain.Entities;
using SmsService.Infrastructure.Data;

namespace SmsService.Infrastructure.Repositories
{
    public class SmsMessageRepository(AppDbContext dbContext) : ISmsMessageRepository
    {
        public async Task<SmsMessage?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.SmsMessages.FindAsync([id], cancellationToken);
        }

        public async Task<IReadOnlyList<SmsMessage>> ListByCustomerAsync(
            Guid customerId, int offset, int limit, CancellationToken cancellationToken)
        {
            return await dbContext.SmsMessages
                .AsNoTracking()
                .Where(message => message.CustomerId == customerId)
                .OrderByDescending(message => message.CreatedAt)
                .ThenBy(message => message.Id)
                .Skip(offset)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task CreateAsync(SmsMessage message, CancellationToken cancellationToken)
        {
            await dbContext.SmsMessages.AddAsync(message, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> UpdateProviderResponseAsync(SmsMessage message, CancellationToken cancellationToken)
        {
            try
            {
                return await dbContext.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (DbUpdateConcurrencyException exception)
                when (exception.Entries.Any(entry => ReferenceEquals(entry.Entity, message)))
            {
                return false;
            }
        }

        public async Task<bool> UpdateAsync(SmsMessage message, CancellationToken cancellationToken)
        {
            dbContext.SmsMessages.Update(message);
            try
            {
                return await dbContext.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}
