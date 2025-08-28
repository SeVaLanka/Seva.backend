using System.ComponentModel.DataAnnotations;

namespace Seva.server.Models
{
    public class Service_category
    {
        [Key]
        public int categoryId { get; set; }
        public required string categoryName { get; set; }
    }
}
