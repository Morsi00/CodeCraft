namespace CodeCraft.DTO
{
    public class HomeDataDto
    {
        public int TotalProjectsCount { get; set; }
        public int TotalTeamMembersCount { get; set; }

        // السكاشن الرئيسية
        public IEnumerable<ServiceDto> Services { get; set; } = new List<ServiceDto>();
        public IEnumerable<IndustryDto> Industries { get; set; } = new List<IndustryDto>();
        public IEnumerable<ProjectCardDto> FeaturedProjects { get; set; } = new List<ProjectCardDto>();
    }
}
