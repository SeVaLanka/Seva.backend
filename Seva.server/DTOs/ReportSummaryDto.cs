namespace Seva.server.DTOs
{
    public class ReportSummaryDto
    {
        public DateTime Date { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
