using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        public double Latitude { get; set; }
        public double Longitude { get; set; }


        // Add FK to Service_category
        public int categoryId { get; set; }
        public Service_category Category { get; set; } = null!;

        // Navigation property
        public ICollection<Review>? Reviews { get; set; }

    }
}
