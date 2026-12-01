using CodeCraft.Data;
using CodeCraft.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeCraft.Repositories
{
    public class ServiceRepository_C : GenericRepository_C<Service>, ServiceRepository_I
    {
        public ServiceRepository_C(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Service>> GetActiveServicesOrderedAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        public async Task<int> GetPublishedCountAsync()
        {
            return await _dbSet
                .AsNoTracking()
                .CountAsync(s => s.IsActive);
        }
    }
}