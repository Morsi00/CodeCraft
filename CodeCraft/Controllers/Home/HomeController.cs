using CodeCraft.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeCraft.Controllers.Home
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly HomeService_I _homeService;

        public HomeController(HomeService_I homeService)
        {
            _homeService = homeService;
        }

        // جلب كل بيانات الصفحة الرئيسية في Request واحد
        // GET: api/home
        [HttpGet]
        public async Task<IActionResult> GetHomeData()
        {
            var result = await _homeService.GetHomeDataAsync();
            return Ok(result);
        }
    }
}