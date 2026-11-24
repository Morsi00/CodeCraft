using CodeCraft.Data;
using CodeCraft.DTO;
using CodeCraft.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeCraft.Repositories
{
    public class ProjectRequestRepository_C : GenericRepository_C<ProjectRequest>, ProjectRequestRepository_I
    {

        public ProjectRequestRepository_C(ApplicationDbContext context) : base(context)
        {
        }


        public async Task<ApiResponse<int>> CreateProjectRequestAsync(CreateProjectRequestDTO dto)
        {
            try
            {
                var projectRequest = new ProjectRequest
                {
                    ClientName = dto.ClientName,
                    Phone = dto.Phone,
                    Email = dto.Email,
                    ProjectName = dto.ProjectName,
                    Description = dto.Description,
                    ReferenceLink = dto.ReferenceLink,
                    Budget = dto.Budget,
                    Duration = dto.Duration,

                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await AddAsync(projectRequest);
                await SaveChangesAsync();

                return new ApiResponse<int>
                {
                    Success = true,
                    Message = "Project request created successfully",
                    Data = projectRequest.Id
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "An error occurred while creating the project request.",
                    Data = 0
                };
            }
        }
        public async Task<IEnumerable<ProjectRequestDetailsDTO>> GetAllProjectRequestsAsync()
        {
            var projectRequests = await _context.ProjectRequests
                .Select(request => new ProjectRequestDetailsDTO
                {
                    Id = request.Id,
                    ClientName = request.ClientName,
                    Phone = request.Phone,
                    Email = request.Email,
                    ProjectName = request.ProjectName,
                    Description = request.Description,
                    ReferenceLink = request.ReferenceLink,
                    Budget = request.Budget,
                    Duration = request.Duration,
                    CreatedAt = request.CreatedAt
                })
                .ToListAsync();

            return projectRequests;
        }
        public async Task<ProjectRequestDetailsDTO?> GetProjectRequestByIdAsync(int id)
        {
            var projectRequest = await _context.ProjectRequests
                .Where(request => request.Id == id)
                .Select(request => new ProjectRequestDetailsDTO
                {
                    Id = request.Id,
                    ClientName = request.ClientName,
                    Phone = request.Phone,
                    Email = request.Email,
                    ProjectName = request.ProjectName,
                    Description = request.Description,
                    ReferenceLink = request.ReferenceLink,
                    Budget = request.Budget,
                    Duration = request.Duration,
                    CreatedAt = request.CreatedAt
                })
                .FirstOrDefaultAsync();

            return projectRequest;
        }
    }

}
