using CodeCraft.Data;
using CodeCraft.DTO;
using CodeCraft.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeCraft.Repositories
{
    public class ProjectRepository_C : GenericRepository_C<Project>, ProjectRepository_I
    {
        public ProjectRepository_C(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<(IEnumerable<Project> Items, int TotalCount)> GetFilteredProjectsAsync(ProjectFilterDto filter)
        {
            // 1. نجيب المشاريع المنشورة فقط مع الخدمة والقطاع
            var query = _dbSet
                .AsNoTracking()
                .Include(p => p.Service)
                .Include(p => p.Industry)
                .Where(p => p.IsPublished);

            // 2. الفلترة حسب الخدمة (لو اختار تاب معينة)
            if (filter.ServiceId.HasValue && filter.ServiceId.Value > 0)
            {
                query = query.Where(p => p.ServiceId == filter.ServiceId.Value);
            }

            // 3. البحث بالاسم أو الوصف أو التقنية (Skill)
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search.Trim().ToLower();
                query = query.Where(p =>
                    p.Title.ToLower().Contains(searchTerm) ||
                    p.ShortDescription.ToLower().Contains(searchTerm) ||
                    p.ProjectSkills.Any(ps => ps.Skill.Name.ToLower().Contains(searchTerm))
                );
            }

            // 4. نحسب الإجمالي بعد الفلترة وقبل تقسيم الصفحات
            var totalCount = await query.CountAsync();

            // 5. الترتيب (الأحدث أو الأقدم)
            query = filter.SortBy?.ToLower() == "oldest"
                ? query.OrderBy(p => p.CompletedAt).ThenBy(p => p.CreatedAt)
                : query.OrderByDescending(p => p.CompletedAt).ThenByDescending(p => p.CreatedAt);

            // 6. تقسيم الصفحات (Pagination)
            var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize < 1 ? 9 : filter.PageSize;

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<int> GetPublishedCountAsync()
        {
            return await _dbSet.CountAsync(p => p.IsPublished);
        }
        public async Task<Project?> GetProjectBySlugAsync(string slug)
        {
            return await _dbSet
                .AsNoTracking()
                .AsSplitQuery() // عشان ميحصلش بطء مع تعدد الجداول المرتبطة
                .Include(p => p.Service)
                .Include(p => p.Industry)
                .Include(p => p.Details)
                .Include(p => p.Images)
                .Include(p => p.Highlights)
                .Include(p => p.Capabilities)
                .Include(p => p.ClientBenefits)
                .Include(p => p.ProjectSkills)
                    .ThenInclude(ps => ps.Skill)
                .FirstOrDefaultAsync(p => p.IsPublished && p.Slug == slug);
        }

        public async Task<IEnumerable<Project>> GetRelatedProjectsAsync(int currentProjectId, int? serviceId, int count = 3)
        {
            return await _dbSet
                .AsNoTracking()
                .Include(p => p.Service)
                .Include(p => p.Industry)
                .Where(p => p.IsPublished && p.Id != currentProjectId)
                // نعرض مشاريع نفس الخدمة الأول لو موجودة، وبعدها الأحدث
                .OrderByDescending(p => p.ServiceId == serviceId)
                .ThenByDescending(p => p.CompletedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}