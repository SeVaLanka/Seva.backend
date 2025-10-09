namespace Seva.server.DTOs
{
    public class DashboardOverviewDto
    {
        public int TotalUsers { get; set; }
        public int NewUsers { get; set; }
        public int TotalBookings { get; set; }
        public decimal RevenueLast30Days { get; set; }
        public int WarningsIssued { get; set; }
        public double CompletedPercentage { get; set; }
    }
}
