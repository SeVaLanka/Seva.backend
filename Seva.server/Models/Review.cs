using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Review
    {
        [Key]
        public int reviewId { get; set; }

        [ForeignKey("Booking")]
        public int bookingId { get; set; }

        [ForeignKey("User")]
        public int userId { get; set; }

        [ForeignKey("Provider_details")]
        public int providerId { get; set; }
        public Provider_details Provider { get; set; } = null!;


        public float rating { get; set; }
        public required string reviewText { get; set; }

       
    }
}
