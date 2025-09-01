using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Seva.server.Models;
using Seva.Server.Data;


namespace sevalanka_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReviewController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/review
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] Review review)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            // Update provider's avg rating
            var avgRating = await _context.Reviews
                .Where(r => r.providerId == review.providerId)
                .AverageAsync(r => r.rating);

            var provider = await _context.ProviderDetails.FindAsync(review.providerId);
            if (provider != null)
            {
                provider.service_value = avgRating; // reuse field or add new "AvgRating"
                await _context.SaveChangesAsync();
            }

            return Ok(review);
        }

        // GET: api/review/provider/5
        [HttpGet("provider/{providerId}")]
        public async Task<IActionResult> GetReviewsForProvider(int providerId)
        {
            var reviews = await _context.Reviews
                .Where(r => r.providerId == providerId)
                .ToListAsync();

            return Ok(reviews);
        }
    }
}
