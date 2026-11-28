using CodeCraft.DTO;

namespace CodeCraft.Services
{
    public interface TeamMemberService_I
    {
        Task<TeamSummaryDto> GetTeamMembersAsync(string? search);
    }
}
