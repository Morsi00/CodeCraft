using CodeCraft.Data;
using CodeCraft.DTO;
using CodeCraft.Models;
using CodeCraft.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeCraft.Controllers.LandingPages
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectRequestsController : ControllerBase
    {
        private readonly ProjectRequestService_I _projectRequestService;
        public ProjectRequestsController(ProjectRequestService_I projectRequestService)
        {

            _projectRequestService = projectRequestService;



        }


        [HttpPost]

        public async Task<IActionResult> CreateProjectRequestAsync(CreateProjectRequestDTO dto)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);


            var response = await _projectRequestService.CreateProjectRequestAsync(dto);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProjectRequests()
        {
            var response = await _projectRequestService.GetAllProjectRequestsAsync();

            if (!response.Success)
                return StatusCode(500, response);

            return Ok(response);
        }


        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProjectRequestById(int id)
        {
            var response = await _projectRequestService.GetProjectRequestByIdAsync(id);

            if (!response.Success)
                return NotFound(response);

            return Ok(response);
        }
    

    [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProjectRequest(int id)
        {
            var response = await _projectRequestService.DeleteProjectRequestAsync(id);

            if (!response.Success)
            {
                if (response.Message == "Project request not found.")
                    return NotFound(response);

                return StatusCode(500, response);
            }

            return Ok(response);
        }
    }
    }
