using Microsoft.EntityFrameworkCore;
using Seva.Server.Data;
using Seva.server.DTOs;
using Seva.server.Interfaces;

namespace Seva.server.Services
{
    public class ProviderService : IProviderService
    {
        private readonly AppDbContext _context;

        public ProviderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProviderDto>> GetAllProvidersAsync()
        {
            return await _context.ProviderDetails
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .Select(static p => new ProviderDto
                {
                    ProviderId = p.provider_id,
                    Bio = p.bio,
                    Experience = p.experience,
                    PricePerHour = p.price_per_hour,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,

                    // Category
                    categoryId = p.categoryId,
                    categoryName = p.Category.categoryName,
                    categoryDescription = p.Category.categoryDescription,

                    // Computed
                    AverageRating = p.Reviews.Any() ? p.Reviews.Average(r => r.rating) : 0,
                    ReviewCount = p.Reviews.Count
                })
                .ToListAsync();
        }

        public async Task<ProviderDto?> GetProviderByIdAsync(int providerId)
        {
            var provider = await _context.ProviderDetails
                .Include(p => p.Category)
                .Include(p => p.Reviews)
                .FirstOrDefaultAsync(p => p.provider_id == providerId);

            if (provider == null) return null;

            return new ProviderDto
            {
                ProviderId = provider.provider_id,
                Bio = provider.bio,
                Experience = provider.experience,
                PricePerHour = provider.price_per_hour,
                Latitude = provider.Latitude,
                Longitude = provider.Longitude,

                // Category
                categoryId = provider.categoryId,
                categoryName = provider.Category.categoryName,
                categoryDescription = provider.Category.categoryDescription,

                // Computed
                AverageRating = provider.Reviews.Count != 0 ? provider.Reviews.Average(r => r.rating) : 0,
                ReviewCount = provider.Reviews.Count
            };
        }
    }
}
