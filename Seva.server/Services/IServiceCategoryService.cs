using Seva.server.DTOs.ServiceCategory;

namespace Seva.server.Services
{
    public interface IServiceCategoryService
    {
        Task<IEnumerable<ServiceCategoryDto>> GetAllAsync(string? search, bool? isActive);
        Task<ServiceCategoryDto?> GetByIdAsync(int id);
        Task<ServiceCategoryDto> CreateAsync(CreateServiceCategoryDto dto);
        Task<bool> UpdateAsync(int id, UpdateServiceCategoryDto dto);
        Task<bool> ToggleStatusAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
