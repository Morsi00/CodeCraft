using CodeCraft.DTO;
using CodeCraft.UnitOfWork;

namespace CodeCraft.Services
{
    public class ServiceService_C : ServiceService_I
    {
        private readonly UnitOfWork_I _unitOfWork;

        public ServiceService_C(UnitOfWork_I unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServicesSummaryDto> GetServicesSummaryAsync()
        {
            var services = await _unitOfWork.Services.GetActiveServicesOrderedAsync();
            var totalProjects = await _unitOfWork.Projects.GetPublishedCountAsync();

            var serviceDtos = services.Select(s => new ServiceDto
            {
                Id = s.Id,
                Title = s.Title,
                IconPath = s.IconPath
            }).ToList();

            return new ServicesSummaryDto
            {
                TotalProjectsCount = totalProjects,
                Services = serviceDtos
            };
        }
    }
}