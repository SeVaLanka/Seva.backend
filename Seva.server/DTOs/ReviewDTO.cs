using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Seva.server.DTOs
{
    public class ReviewCreateDto
    {
        public int ReviewId { get; set; }
        public int BookingId { get; set; }
        public int UserId { get; set; }

        public int ProviderId { get; set; }
        public float Rating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
    }

    public class ReviewResponseDto
    {
        public int ReviewId { get; set; }
        public int ProviderId { get; set; }
        public int UserId { get; set; }
        public float Rating { get; set; }
        public string ReviewText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }



}
