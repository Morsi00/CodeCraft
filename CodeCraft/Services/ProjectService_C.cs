using CodeCraft.DTO;
using CodeCraft.UnitOfWork;

namespace CodeCraft.Services
{
    public class ProjectService_C : ProjectService_I
    {
        private readonly UnitOfWork_I _unitOfWork;

        public ProjectService_C(UnitOfWork_I unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedProjectsDto> GetProjectsAsync(ProjectFilterDto filter)
        {
            // نجيب المشاريع والعدد الإجمالي من الداتابيز
            var (projects, totalCount) = await _unitOfWork.Projects.GetFilteredProjectsAsync(filter);

            // نحول كل مشروع لشكل الكارت
            var cards = projects.Select(p => new ProjectCardDto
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

            // نحسب فاضل كام مشروع لزرار "تحميل المزيد"
            int pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            int pageSize = filter.PageSize < 1 ? 9 : filter.PageSize;
            int shownCount = pageNumber * pageSize;
            int remaining = totalCount > shownCount ? totalCount - shownCount : 0;

            return new PagedProjectsDto
            {
                Items = cards,
                TotalCount = totalCount,
                RemainingCount = remaining
            };
        }
        public async Task<ProjectDetailsDto?> GetProjectDetailsBySlugAsync(string slug)
        {
            var project = await _unitOfWork.Projects.GetProjectBySlugAsync(slug);
            if (project == null) return null;

            var related = await _unitOfWork.Projects.GetRelatedProjectsAsync(project.Id, project.ServiceId, 3);

            return new ProjectDetailsDto
            {
                Id = project.Id,
                Slug = project.Slug,
                Title = project.Title,
                BadgeText = project.BadgeText,
                ShortDescription = project.ShortDescription,
                MainImagePath = project.MainImagePath,
                ProjectUrl = project.ProjectUrl,
                Year = project.CompletedAt?.Year,

                ServiceId = project.ServiceId,
                ServiceTitle = project.Service?.Title,
                IndustryTitle = project.Industry?.Title,

                // بيانات جدول ProjectDetail
                CaseCode = project.Details?.CaseCode,
                ProjectType = project.Details?.ProjectType,
                ClientName = project.Details?.ClientName,
                ServiceSummary = project.Details?.ServiceSummary,
                ChallengeText = project.Details?.ChallengeText,
                SolutionText = project.Details?.SolutionText,

                // التقنيات المستخدمة
                Skills = project.ProjectSkills.Select(ps => ps.Skill.Name).ToList(),

                // معرض الصور مرتب
                Images = project.Images
                    .OrderBy(i => i.DisplayOrder)
                    .Select(i => new ProjectImageDto
                    {
                        Id = i.Id,
                        ImagePath = i.ImagePath,
                        Title = i.Title,
                        Description = i.Description
                    }).ToList(),

                // الـ 3 شرائط تحت المعرض
                Highlights = project.Highlights
                    .OrderBy(h => h.DisplayOrder)
                    .Select(h => new ProjectFeatureItemDto
                    {
                        Id = h.Id,
                        Icon = h.Icon,
                        Title = h.Title,
                        Description = h.Description
                    }).ToList(),

                // أبرز المزايا
                Capabilities = project.Capabilities
                    .OrderBy(c => c.DisplayOrder)
                    .Select(c => new ProjectFeatureItemDto
                    {
                        Id = c.Id,
                        Icon = c.Icon,
                        Title = c.Title,
                        Description = c.Description
                    }).ToList(),

                // ماذا يحصل عليه العميل
                ClientBenefits = project.ClientBenefits
                    .OrderBy(b => b.DisplayOrder)
                    .Select(b => new ProjectFeatureItemDto
                    {
                        Id = b.Id,
                        Icon = b.Icon,
                        Title = b.Title,
                        Description = b.Description
                    }).ToList(),

                // مشاريع أخرى
                RelatedProjects = related.Select(r => new ProjectCardDto
                {
                    Id = r.Id,
                    Slug = r.Slug,
                    Title = r.Title,
                    BadgeText = r.BadgeText,
                    ShortDescription = r.ShortDescription,
                    MainImagePath = r.MainImagePath,
                    Year = r.CompletedAt?.Year,
                    ServiceTitle = r.Service?.Title,
                    IndustryTitle = r.Industry?.Title
                }).ToList()
            };
        }
    }
}