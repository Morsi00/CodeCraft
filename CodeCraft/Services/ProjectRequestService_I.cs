using CodeCraft.DTO;
using CodeCraft.Models;

namespace CodeCraft.Services
{
    public interface ProjectRequestService_I : GenericService_I<ProjectRequest> 
    {
        Task<ApiResponse<int>> CreateProjectRequestAsync(
                        CreateProjectRequestDTO dto);

        Task<ApiResponse<IEnumerable<ProjectRequestDetailsDTO>>> GetAllProjectRequestsAsync();
        Task<ApiResponse<ProjectRequestDetailsDTO>> GetProjectRequestByIdAsync(int id);

        Task<ApiResponse<bool>> DeleteProjectRequestAsync(int id);
    }
}
