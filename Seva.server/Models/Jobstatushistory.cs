using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Jobstatushistory
    {
        [Key]
        public int statusId { get; set; }

        [ForeignKey("Booking")]
        public int bookingId { get; set; }
    }
}
