using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Admin
    {
        [Key]
        public int adminId { get; set; }

        [ForeignKey("User")]
        public int userId { get; set; }

        public required string permission { get; set; }
    }
}
