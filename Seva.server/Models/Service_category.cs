using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Service_category
    {
        [Key]
        public int categoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public required string categoryName { get; set; }

        [Required]
        [MaxLength(500)]
        public required string categoryDescription { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
