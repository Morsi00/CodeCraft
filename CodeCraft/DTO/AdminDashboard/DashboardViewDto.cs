namespace CodeCraft.DTO.AdminDashboard
{
    public class DashboardViewDto
    {
        public DashboardStatsDto Stats { get; set; }
        public IEnumerable<ProjectRequestDetailsDTO> LatestRequests { get; set; }
    }
}
