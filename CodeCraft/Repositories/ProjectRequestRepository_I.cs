using CodeCraft.DTO;
using CodeCraft.Models;

namespace CodeCraft.Repositories
{
    public interface ProjectRequestRepository_I : GenericRepository_I<ProjectRequest> 
    {


        Task<ApiResponse<int>> CreateProjectRequestAsync(
                   CreateProjectRequestDTO dto);



        Task<IEnumerable<ProjectRequestDetailsDTO>> GetAllProjectRequestsAsync();

        Task<ProjectRequestDetailsDTO?> GetProjectRequestByIdAsync(int id);
    }
}
