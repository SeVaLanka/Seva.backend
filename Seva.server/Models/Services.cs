using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seva.server.Models
{
    public class Services
    {
        [Key]
        public int serviceId { get; set; }

        [ForeignKey("Provider_details")]
        public int providerId { get; set; }

        [ForeignKey("Service_category")]
        public int categoryId { get; set; }
        public required string serviceName { get; set; }
        public required string description { get; set; }
        public required float price { get; set; }
    }
}
