using Microsoft.EntityFrameworkCore;
using Seva.server.DTOs;
using Seva.server.Data;

namespace Seva.server.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly AppDbContext _context;

        public AdminDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardOverviewDto> GetOverviewAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var newUsers = await _context.Users
                .Where(u => u.createdAt >= DateTime.UtcNow.AddDays(-30))
                .CountAsync();

            var totalBookings = await _context.Bookings.CountAsync();
            var revenue30 = await _context.Bookings
                .Where(b => b.BookingDate >= DateTime.UtcNow.AddDays(-30))
                .SumAsync(b => (decimal)b.totalPrice);

            var warnings = await _context.Reports.CountAsync();
            var completedBookings = await _context.Bookings
                .Where(b => b.status == "Completed")
                .CountAsync();

            double completedPercent = totalBookings == 0
                ? 0
                : Math.Round((double)completedBookings / totalBookings * 100, 2);

            return new DashboardOverviewDto
            {
                TotalUsers = totalUsers,
                NewUsers = newUsers,
                TotalBookings = totalBookings,
                RevenueLast30Days = revenue30,
                WarningsIssued = warnings,
                CompletedPercentage = completedPercent
            };
        }

        public async Task<IEnumerable<UserRegistrationChartDto>> GetUserRegistrationsAsync()
        {
            return await _context.Users
                .GroupBy(u => new { u.createdAt.Year, u.createdAt.Month })
                .Select(g => new UserRegistrationChartDto
                {
                    Month = $"{g.Key.Year}-{g.Key.Month:00}",
                    Count = g.Count()
                })
                .OrderBy(g => g.Month)
                .ToListAsync();
        }

        public async Task<IEnumerable<BookingByCategoryDto>> GetBookingsByCategoryAsync()
        {
            return await _context.Bookings
                .Include(b => b.Services)
                .ThenInclude(s => s.Service_category)
                .GroupBy(b => b.Service.Service_category.categoryName)
                .Select(g => new BookingByCategoryDto
                {
                    CategoryName = g.Key,
                    BookingCount = g.Count()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ReportSummaryDto>> GetRecentReportsAsync()
        {
            return await _context.Reports
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .Select(r => new ReportSummaryDto
                {
                    Date = r.CreatedAt,
                    UserName = r.User.userName,
                    Category = r.Category,
                    Description = r.Description
                })
                .ToListAsync();
        }
    }
}
