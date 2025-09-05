using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Reports
    {
        [Key]
        public int ReportId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Provider_details")]
        public int ProviderId { get; set; }

        public required String Tile { get; set; }

        public required String Description { get; set; }

        public required String Status { get; set; }

        public TimeSpan CreateAt { get; set; }

        public TimeSpan UpdateAt { get; set; }

        [ForeignKey("Admin")]

        public int adminId { get; set; }
    }
}
    