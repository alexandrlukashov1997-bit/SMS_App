using SmsService.Application.Models;
using SmsService.Application.Models.Customer;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmsService.Application.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerDTO>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);
        Task<CustomerDTO> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<CustomerDTO> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken);
        Task<CustomerDTO> CreateAsync(CustomerCreate request, CancellationToken cancellationToken);
        Task<CustomerDTO> UpdateAsync(Guid id, CustomerUpdate request, CancellationToken cancellationToken);
        Task DeleteAsync(Guid creditNumber, CancellationToken cancellationToken);
    }
}
