namespace CodeCraft.DTO
{
    public class TeamMemberDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string JobTitle { get; set; } = null!;
        public string? ImagePath { get; set; }
        public string? Specialty { get; set; }
        public string? RoleBadge { get; set; }
        public string? PrimaryTech { get; set; }
        public string? Seniority { get; set; }
    }
}