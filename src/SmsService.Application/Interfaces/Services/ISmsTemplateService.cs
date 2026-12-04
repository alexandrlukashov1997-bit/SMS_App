using SmsService.Application.Models;
using SmsService.Application.Models.SmsTemplate;

namespace SmsService.Application.Interfaces.Services
{
    public interface ISmsTemplateService
    {
        Task<PagedResult<SmsTemplateDTO>> ListAsync(int page, int pageSize, CancellationToken cancellationToken);
        Task<SmsTemplateDTO> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<SmsTemplateDTO> CreateAsync(SmsTemplateCreate request, CancellationToken cancellationToken);
        Task<SmsTemplateDTO> UpdateAsync(Guid id, SmsTemplateUpdate request, CancellationToken cancellationToken);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
