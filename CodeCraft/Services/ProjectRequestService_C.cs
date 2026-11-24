using CodeCraft.DTO;
using CodeCraft.Models;
using CodeCraft.Repositories;

namespace CodeCraft.Services
{
    public class ProjectRequestService_C : GenericService_C<ProjectRequest>, ProjectRequestService_I 
    {
        private readonly ProjectRequestRepository_I _projectRequestRepository;
        public ProjectRequestService_C(ProjectRequestRepository_I projectRequestRepository) : base(projectRequestRepository)
        {
            _projectRequestRepository = projectRequestRepository;
        }


        public async Task<ApiResponse<int>> CreateProjectRequestAsync(CreateProjectRequestDTO dto)
        {


            return await _projectRequestRepository.CreateProjectRequestAsync(dto);

        }

        public async Task<ApiResponse<IEnumerable<ProjectRequestDetailsDTO>>> GetAllProjectRequestsAsync()
        {
            try
            {
                var projectRequests = await _projectRequestRepository.GetAllProjectRequestsAsync();

                return new ApiResponse<IEnumerable<ProjectRequestDetailsDTO>>
                {
                    Success = true,
                    Message = "Project requests retrieved successfully.",
                    Data = projectRequests
                };
            }
            catch (Exception)
            {
                return new ApiResponse<IEnumerable<ProjectRequestDetailsDTO>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving project requests.",
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<ProjectRequestDetailsDTO>> GetProjectRequestByIdAsync(int id)
        {
            try
            {
                var projectRequest = await _projectRequestRepository.GetProjectRequestByIdAsync(id);

                if (projectRequest == null)
                {
                    return new ApiResponse<ProjectRequestDetailsDTO>
                    {
                        Success = false,
                        Message = "Project request not found.",
                        Data = null
                    };
                }

                return new ApiResponse<ProjectRequestDetailsDTO>
                {
                    Success = true,
                    Message = "Project request retrieved successfully.",
                    Data = projectRequest
                };
            }
            catch (Exception)
            {
                return new ApiResponse<ProjectRequestDetailsDTO>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the project request.",
                    Data = null
                };
            }
        }


        public async Task<ApiResponse<bool>> DeleteProjectRequestAsync(int id)
        {
            try
            {
                var projectRequest = await _projectRequestRepository.GetByIdAsync(id);

                if (projectRequest == null)
                {
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Project request not found.",
                        Data = false
                    };
                }

                _projectRequestRepository.Delete(projectRequest);

                await _projectRequestRepository.SaveChangesAsync();

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Project request deleted successfully.",
                    Data = true
                };
            }
            catch (Exception)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the project request.",
                    Data = false
                };
            }
        }
        //{
    }
}
