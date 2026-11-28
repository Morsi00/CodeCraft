using CodeCraft.Data;
using CodeCraft.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeCraft.Repositories
{
    public class TeamMemberRepository_C : GenericRepository_C<TeamMember>, TeamMemberRepository_I
    {
        public TeamMemberRepository_C(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<TeamMember>> GetActiveMembersAsync(string? search)
        {
            var query = _dbSet
                .AsNoTracking()
                .Where(m => m.IsActive);

            // البحث بالاسم أو المسمى الوظيفي أو التخصص أو التقنية
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(m =>
                    m.FullName.ToLower().Contains(term) ||
                    m.JobTitle.ToLower().Contains(term) ||
                    (m.Specialty != null && m.Specialty.ToLower().Contains(term)) ||
                    (m.PrimaryTech != null && m.PrimaryTech.ToLower().Contains(term))
                );
            }

            return await query
                .OrderBy(m => m.DisplayOrder)
                .ToListAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _dbSet.CountAsync(m => m.IsActive);
        }
    }
}