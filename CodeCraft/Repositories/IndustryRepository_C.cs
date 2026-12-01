using CodeCraft.Data;
using CodeCraft.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeCraft.Repositories
{
    public class IndustryRepository_C : GenericRepository_C<Industry>, IndustryRepository_I
    {
        public IndustryRepository_C(ApplicationDbContext context) : base(context)
        {
            
        }
        public async Task<int> GetCountIndusyriesAsync()
        {
            return await _dbSet.AsNoTracking()
                .CountAsync(i=>i.IsActive);
        }
    }
}
