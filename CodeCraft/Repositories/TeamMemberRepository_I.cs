using CodeCraft.Models;

namespace CodeCraft.Repositories
{
    public interface TeamMemberRepository_I : GenericRepository_I<TeamMember>
    {
        Task<IEnumerable<TeamMember>> GetActiveMembersAsync(string? search);
        Task<int> GetActiveCountAsync();
    }
}