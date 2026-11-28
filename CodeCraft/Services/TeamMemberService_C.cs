using CodeCraft.DTO;
using CodeCraft.UnitOfWork;

namespace CodeCraft.Services
{
    public class TeamMemberService_C : TeamMemberService_I
    {
        private readonly UnitOfWork_I _unitOfWork;

        public TeamMemberService_C(UnitOfWork_I unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TeamSummaryDto> GetTeamMembersAsync(string? search)
        {
            var members = await _unitOfWork.TeamMembers.GetActiveMembersAsync(search);
            var totalCount = await _unitOfWork.TeamMembers.GetActiveCountAsync();

            var memberDtos = members.Select(m => new TeamMemberDto
            {
                Id = m.Id,
                FullName = m.FullName,
                JobTitle = m.JobTitle,
                ImagePath = m.ImagePath,
                Specialty = m.Specialty,
                RoleBadge = m.RoleBadge,
                PrimaryTech = m.PrimaryTech,
                Seniority = m.Seniority
            }).ToList();

            return new TeamSummaryDto
            {
                TotalMembersCount = totalCount,
                Members = memberDtos
            };
        }
    }
}