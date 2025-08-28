using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Notification
    {
        [Key]
        public int notificationId { get; set; }

        [ForeignKey("User")]
        public int userId { get; set; }
        public string message { get; set; }
        public string type { get; set; } // e.g., "order", "message", "alert"
        public bool isRead { get; set; }
    }
}
