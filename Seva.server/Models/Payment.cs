using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Payment
    {
        [Key]
        public int paymentId { get; set; }
        [ForeignKey("Booking")]

        public int bookingId { get; set; }
        public required string paymentMethod { get; set; }
        public required string paymentStatus { get; set; }
        public DateTime paymentDate { get; set; }
        public double amount { get; set; }
    }
}
