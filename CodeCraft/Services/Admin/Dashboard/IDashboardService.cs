using CodeCraft.DTO.AdminDashboard;

namespace CodeCraft.Services.Admin.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardViewDto> GetDashboardDataAsync();
    }
}
