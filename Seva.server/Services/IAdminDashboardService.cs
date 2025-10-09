using Seva.server.DTOs;

namespace Seva.server.Services
{
    public interface IAdminDashboardService
    {
        Task<DashboardOverviewDto> GetOverviewAsync();
        Task<IEnumerable<UserRegistrationChartDto>> GetUserRegistrationsAsync();
        Task<IEnumerable<BookingByCategoryDto>> GetBookingsByCategoryAsync();
        Task<IEnumerable<ReportSummaryDto>> GetRecentReportsAsync();
    }
}
