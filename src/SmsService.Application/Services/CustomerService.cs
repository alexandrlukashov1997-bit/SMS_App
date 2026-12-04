using AutoMapper;
using SmsService.Application.Interfaces.Repositories;
using SmsService.Application.Interfaces.Services;
using SmsService.Application.Models;
using SmsService.Application.Models.Customer;
using SmsService.Domain.Entities;

namespace SmsService.Application.Services
{
    public class CustomerService(ICustomerRepository repository, IMapper mapper) : ICustomerService
    {
        public async Task<CustomerDTO> CreateAsync(CustomerCreate request, CancellationToken cancellationToken)
        {
            var customer = mapper.Map<Customer>(request);

            var created = await repository.CreateAsync(customer, cancellationToken);
            if (!created)
            {
                throw new InvalidOperationException("Customer was not created.");
            }

            return mapper.Map<CustomerDTO>(customer);
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var customer = await repository.FindByIdAsync(id, cancellationToken);
            if (customer is null || !await repository.DeleteAsync(customer.Id, cancellationToken))
            {
                throw new KeyNotFoundException("Customer cannot be deleted.");
            }
        }

        public async Task<CustomerDTO> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            var customer = await repository.FindByIdAsync(id, cancellationToken);
            if (customer is null)
            {
                throw new KeyNotFoundException($"Customer with Id '{id}' is not found.");
            }
            return mapper.Map<CustomerDTO>(customer);
        }

        public async Task<CustomerDTO> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken)
        {
            var customer = await repository.FindByCreditNumberAsync(creditNumber, cancellationToken);
            if (customer is null)
            {
                throw new KeyNotFoundException($"Customer with credit number '{creditNumber}' is not found.");
            }
            return mapper.Map<CustomerDTO>(customer);
        }

        public async Task<PagedResult<CustomerDTO>> ListAsync(int page, int pageSize, CancellationToken cancellationToken)
        {
            var customers = await repository.ListAsync((page - 1) * pageSize, pageSize + 1, cancellationToken);

            return new PagedResult<CustomerDTO>
            {
                Items = mapper.Map<CustomerDTO[]>(customers.Take(pageSize)),
                Page = page,
                PageSize = pageSize,
                HasNextPage = customers.Count > pageSize
            };
        }

        public async Task<CustomerDTO> UpdateAsync(Guid id, CustomerUpdate request, CancellationToken cancellationToken)
        {
            var customer = await repository.FindByIdAsync(id, cancellationToken);
            if (customer is null)
            {
                throw new KeyNotFoundException($"Customer with Id '{id}' is not found.");
            }

            mapper.Map(request, customer);

            var updated = await repository.UpdateAsync(customer, cancellationToken);
            if (!updated)
            {
                throw new InvalidOperationException("Customer was not updated.");
            }

            return mapper.Map<CustomerDTO>(customer);
        }
    }
}
