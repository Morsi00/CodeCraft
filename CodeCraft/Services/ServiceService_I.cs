using CodeCraft.DTO;

namespace CodeCraft.Services
{
    public interface ServiceService_I
    {
        Task<ServicesSummaryDto> GetServicesSummaryAsync();
    }
}