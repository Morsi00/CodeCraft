using CodeCraft.DTO.AdminDashboard;
using CodeCraft.UnitOfWork;

namespace CodeCraft.Services.Admin.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly UnitOfWork_I UnitOfWork;
        public DashboardService(UnitOfWork_I unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

  

        public async Task<DashboardViewDto> GetDashboardDataAsync()
        {
           var stats = new DashboardStatsDto
           {
             TotalProjects = await UnitOfWork.Projects.GetPublishedCountAsync(),
               TotalCrewMembers = await UnitOfWork.TeamMembers.GetActiveCountAsync(),
               TotalPartners = 42, // ثابته دلوقتي لحد ما اعرف هنعمل فيها ايه بعدين
               TotalServices = await UnitOfWork.Services.GetPublishedCountAsync(),
               TotalSectors = await UnitOfWork.Industrys.GetCountIndusyriesAsync()
           };
            var latestRequests = await UnitOfWork.ProjectRequests.GetAllProjectRequestsAsync();
            return new DashboardViewDto
            {
                Stats = stats,
                LatestRequests = latestRequests
            };
        }
    }
}
