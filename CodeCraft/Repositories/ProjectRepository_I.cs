using CodeCraft.DTO;
using CodeCraft.Models;

namespace CodeCraft.Repositories
{
    public interface ProjectRepository_I : GenericRepository_I<Project>
    {
        Task<(IEnumerable<Project> Items, int TotalCount)> GetFilteredProjectsAsync(ProjectFilterDto filter);
        Task<int> GetPublishedCountAsync();
        Task<Project?> GetProjectBySlugAsync(string slug);
        Task<IEnumerable<Project>> GetRelatedProjectsAsync(int currentProjectId, int? serviceId, int count = 3);
    }
}
