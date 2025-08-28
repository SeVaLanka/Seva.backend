using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Availability")]
        public int AvailabilityId { get; set; }

        [ForeignKey("Provider_details")]
        public int ProviderId { get; set; }

        [ForeignKey("Services")]
        public int ServiceId { get; set; }

        public DateTime BookingDate { get; set; }
        public required string status { get; set; }
        public float totalPrice { get; set; }
        public required string paymentMethod { get; set; }
    }
}
