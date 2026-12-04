using Microsoft.EntityFrameworkCore;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Domain.Entities;
using SmsService.Infrastructure.Data;

namespace SmsService.Infrastructure.Repositories
{
    public class SmsTemplateRepository(AppDbContext dbContext) : ISmsTemplateRepository
    {
        public async Task<bool> CreateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken)
        {
            await dbContext.SmsTemplates.AddAsync(smsTemplate, cancellationToken);
            return await dbContext.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var deletedRows = await dbContext.SmsTemplates
                .Where(template => template.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            return deletedRows > 0;
        }

        public async Task<SmsTemplate?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.SmsTemplates
                .FindAsync([id], cancellationToken);
        }

        public async Task<IReadOnlyList<SmsTemplate>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
        {
            return await dbContext.SmsTemplates
                .AsNoTracking()
                .OrderBy(template => template.Id)
                .Skip(offset)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(SmsTemplate smsTemplate, CancellationToken cancellationToken)
        {
            dbContext.SmsTemplates.Update(smsTemplate);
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
