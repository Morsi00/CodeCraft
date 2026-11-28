using CodeCraft.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeCraft.Controllers.Team
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeamController : ControllerBase
    {
        private readonly TeamMemberService_I _teamService;

        public TeamController(TeamMemberService_I teamService)
        {
            _teamService = teamService;
        }

        // جلب أعضاء الفريق مع إمكانية البحث
        // GET: api/team?search=ai
        [HttpGet]
        public async Task<IActionResult> GetTeam([FromQuery] string? search)
        {
            var result = await _teamService.GetTeamMembersAsync(search);
            return Ok(result);
        }
    }
}