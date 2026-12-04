using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using SmsService.Application.Exceptions;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Domain.Entities;
using SmsService.Infrastructure.Data;

namespace SmsService.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
    {
        public async Task<bool> CreateAsync(Customer customer, CancellationToken cancellationToken)
        {
            await dbContext.Customers.AddAsync(customer, cancellationToken);
            try
            {
                return await dbContext.SaveChangesAsync(cancellationToken) > 0;
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException sqlException
                && sqlException.Errors.Cast<SqlError>().Any(error =>
                    error.Number is 2601 or 2627
                    && error.Message.Contains("'IX_Customers_CreditNumber'", StringComparison.Ordinal)))
            {
                throw new ResourceConflictException("A customer with this credit number already exists.", exception);
            }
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
