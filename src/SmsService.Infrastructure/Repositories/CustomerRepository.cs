using Microsoft.EntityFrameworkCore;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Domain.Entities;
using SmsService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
    {
        public async Task<bool> CreateAsync(Customer customer, CancellationToken cancellationToken)
        {
            await dbContext.Customers.AddAsync(customer, cancellationToken);
            return await dbContext.SaveChangesAsync(cancellationToken) > 0;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var deletedRows = await dbContext.Customers
                .Where(c => c.Id == id)
                .ExecuteDeleteAsync(cancellationToken);

            return deletedRows > 0;
        }

        public async Task<Customer?> FindByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken)
        {
            return await dbContext.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CreditNumber == creditNumber, cancellationToken);
        }

        public async Task<Customer?> FindByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await dbContext.Customers
                .FindAsync([id], cancellationToken);
        }

        public async Task<IReadOnlyList<Customer>> ListAsync(int offset, int limit, CancellationToken cancellationToken)
        {
            return await dbContext.Customers
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .Skip(offset)
                .Take(limit)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken)
        {
            dbContext.Customers.Update(customer);
            return await dbContext.SaveChangesAsync(cancellationToken) > 0;
        }
    }
}
