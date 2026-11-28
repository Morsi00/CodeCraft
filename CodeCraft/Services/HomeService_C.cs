using CodeCraft.DTO;
using CodeCraft.Models;
using CodeCraft.UnitOfWork;

namespace CodeCraft.Services
{
    public class HomeService_C : HomeService_I
    {
        private readonly UnitOfWork_I _unitOfWork;

        public HomeService_C(UnitOfWork_I unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<HomeDataDto> GetHomeDataAsync()
        {
            // 1. الإحصائيات
            var totalProjects = await _unitOfWork.Projects.GetPublishedCountAsync();
            var totalMembers = await _unitOfWork.TeamMembers.GetActiveCountAsync();

            // 2. الخدمات النشطة ومرتبة
            var services = await _unitOfWork.Services.GetActiveServicesOrderedAsync();
            var serviceDtos = services.Select(s => new ServiceDto
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IconPath = s.IconPath
            }).ToList();

            // 3. القطاعات النشطة ومرتبة
            var allIndustries = await _unitOfWork.Repository<Industry>().GetAllAsync();
            var industryDtos = allIndustries
                .Where(i => i.IsActive)
                .OrderBy(i => i.DisplayOrder)
                .Select(i => new IndustryDto
                {
                    Id = i.Id,
                    Title = i.Title,
                    Description = i.Description,
                    IconPath = i.IconPath
                }).ToList();

            // 4. أحدث 6 مشاريع لسكشن أعمالنا في الرئيسية
            var (projects, _) = await _unitOfWork.Projects.GetFilteredProjectsAsync(new ProjectFilterDto
            {
                PageNumber = 1,
                PageSize = 6
            });

            var projectDtos = projects.Select(p => new ProjectCardDto
            {
                Id = p.Id,
                Slug = p.Slug,
                Title = p.Title,
                BadgeText = p.BadgeText,
                ShortDescription = p.ShortDescription,
                MainImagePath = p.MainImagePath,
                Year = p.CompletedAt?.Year,
                ServiceTitle = p.Service?.Title,
                IndustryTitle = p.Industry?.Title
            }).ToList();

            return new HomeDataDto
            {
                TotalProjectsCount = totalProjects,
                TotalTeamMembersCount = totalMembers,
                Services = serviceDtos,
                Industries = industryDtos,
                FeaturedProjects = projectDtos
            };
        }
    }
}
