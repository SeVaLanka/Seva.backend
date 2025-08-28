using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class UserRoles
    {
        [Key]
        public int UserRoleId { get; set; }

        [Required]
        [MaxLength(50)]
        public required string UserRoleName { get; set; }
    }
}
