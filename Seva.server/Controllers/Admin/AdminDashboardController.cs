using Microsoft.AspNetCore.Mvc;
using Seva.server.Services;

namespace Seva.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminDashboardService _dashboardService;

        public AdminDashboardController(IAdminDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var data = await _dashboardService.GetOverviewAsync();
            return Ok(data);
        }

        [HttpGet("user-registrations")]
        public async Task<IActionResult> GetUserRegistrations()
        {
            var data = await _dashboardService.GetUserRegistrationsAsync();
            return Ok(data);
        }

        [HttpGet("bookings-by-category")]
        public async Task<IActionResult> GetBookingsByCategory()
        {
            var data = await _dashboardService.GetBookingsByCategoryAsync();
            return Ok(data);
        }

        [HttpGet("recent-reports")]
        public async Task<IActionResult> GetRecentReports()
        {
            var data = await _dashboardService.GetRecentReportsAsync();
            return Ok(data);
        }
    }
}
