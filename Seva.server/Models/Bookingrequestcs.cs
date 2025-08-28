using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Bookingrequestcs
    {
        [Key]
        public int RequetId { get; set; }

        [ForeignKey("Booking")]
        public int BookingId { get; set; }

        [ForeignKey("Provider_details")]
        public int ProviderId { get; set; }

        public string Status { get; set; } = "Pending";

        // Optional navigation properties
        public Booking Booking { get; set; }
        public Provider_details Provider { get; set; }
    }
}
