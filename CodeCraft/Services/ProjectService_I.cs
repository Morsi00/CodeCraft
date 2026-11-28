using CodeCraft.DTO;

namespace CodeCraft.Services
{
    public interface ProjectService_I
    {
        Task<PagedProjectsDto> GetProjectsAsync(ProjectFilterDto filter);
        Task<ProjectDetailsDto?> GetProjectDetailsBySlugAsync(string slug);
    }
}
