using CodeCraft.DTO;
using CodeCraft.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeCraft.Controllers.Projects
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectService_I _projectService;
        private readonly ServiceService_I _serviceService;

        public ProjectsController(ProjectService_I projectService, ServiceService_I serviceService)
        {
            _projectService = projectService;
            _serviceService = serviceService;
        }

        // 1. جلب المشاريع مع البحث والفلترة والصفحات
        // GET: api/projects?serviceId=1&search=react&sortBy=newest&pageNumber=1&pageSize=9
        [HttpGet]
        public async Task<IActionResult> GetProjects([FromQuery] ProjectFilterDto filter)
        {
            var result = await _projectService.GetProjectsAsync(filter);
            return Ok(result);
        }

        // 2. جلب تابات الخدمات + إجمالي عدد المشاريع (+32)
        // GET: api/projects/summary
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var result = await _serviceService.GetServicesSummaryAsync();
            return Ok(result);
        }
        // 3. جلب تفاصيل مشروع معين بالـ Slug
        // GET: api/projects/ent-clinic-egypt
        [HttpGet("{slug}")]
        public async Task<IActionResult> GetProjectBySlug(string slug)
        {
            var result = await _projectService.GetProjectDetailsBySlugAsync(slug);
            if (result == null)
            {
                return NotFound(new { message = "المشروع غير موجود" });
            }

            return Ok(result);
        }
    }
}