namespace CodeCraft.DTO
{
    public class TeamSummaryDto
    {
        public int TotalMembersCount { get; set; }
        public IEnumerable<TeamMemberDto> Members { get; set; } = new List<TeamMemberDto>();
    }
}