using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        public required string userName { get; set; }
        public required string userEmail { get; set; }
        public required string userpassword { get; set; }
        public required string userPhone { get; set; }
        public required string userrole { get; set; }
        public required string userProfilePicture { get; set; }
        public required string userAddress { get; set; }
    }
}
