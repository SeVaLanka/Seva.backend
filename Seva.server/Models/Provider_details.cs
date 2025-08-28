using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Provider_details
    {
        [Key]
        public int provider_id { get; set; }
        public required string bio { get; set; }
        public required string experience { get; set; }
        public float price_per_hour { get; set; }
        public float service_value { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        // Optional: calculate duration
        public TimeSpan Duration => EndTime.ToTimeSpan() - StartTime.ToTimeSpan();
        public double latitude { get; set; }
        public double longitude { get; set; }
    }
}
