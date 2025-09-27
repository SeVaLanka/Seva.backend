namespace Seva.server.DTOs
{
    public class ProviderDto
    {
        public int ProviderId { get; set; }
        public required string Bio { get; set; }
        public required string Experience { get; set; }
        public float PricePerHour { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Category info
        public int categoryId { get; set; }
        public required string categoryName { get; set; }
        public string? categoryDescription { get; set; }

        // Computed
        public float AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}
