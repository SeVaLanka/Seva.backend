using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Earning
    {
        [Key]
        public int earningId { get; set; }

        [ForeignKey("User")]
        public int userId { get; set; }

        [ForeignKey("Booking")]
        public int bookingId { get; set; }
        public float amount { get; set; }
        public DateTime date { get; set; }
    }
}
