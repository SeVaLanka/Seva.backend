using Microsoft.EntityFrameworkCore;
using Seva.server.DTOs.ServiceCategory;
using Seva.server.Models;
using Seva.Server.Data;

namespace Seva.server.Services
{
    public class ServiceCategoryService : IServiceCategoryService
    {
        private readonly AppDbContext _context;
 // Ensure this namespace is added to reference AppDbContext
        public ServiceCategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ServiceCategoryDto>> GetAllAsync(string? search, bool? isActive)
        {
            var query = _context.ServiceCategories.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c => c.categoryName.Contains(search) || c.categoryDescription.Contains(search));
            }

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            return await query
                .OrderBy(c => c.categoryName)
                .Select(c => new ServiceCategoryDto
                {
                    CategoryId = c.categoryId,
                    CategoryName = c.categoryName,
                    CategoryDescription = c.categoryDescription,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<ServiceCategoryDto?> GetByIdAsync(int id)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null) return null;

            return new ServiceCategoryDto
            {
                CategoryId = category.categoryId,
                CategoryName = category.categoryName,
                CategoryDescription = category.categoryDescription,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }

        public async Task<ServiceCategoryDto> CreateAsync(CreateServiceCategoryDto dto)
        {
            var category = new Service_category
            {
                categoryName = dto.CategoryName,
                categoryDescription = dto.CategoryDescription,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.ServiceCategories.Add(category);
            await _context.SaveChangesAsync();

            return new ServiceCategoryDto
            {
                CategoryId = category.categoryId,
                CategoryName = category.categoryName,
                CategoryDescription = category.categoryDescription,
                IsActive = category.IsActive,
                CreatedAt = category.CreatedAt
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateServiceCategoryDto dto)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null) return false;

            category.categoryName = dto.CategoryName;
            category.categoryDescription = dto.CategoryDescription;
            category.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleStatusAsync(int id)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null) return false;

            category.IsActive = !category.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.ServiceCategories.FindAsync(id);
            if (category == null) return false;

            _context.ServiceCategories.Remove(category);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
