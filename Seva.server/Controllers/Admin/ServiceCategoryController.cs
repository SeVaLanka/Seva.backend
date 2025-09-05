using Microsoft.AspNetCore.Mvc;
using Seva.server.DTOs.ServiceCategory;
using Seva.server.Services;

namespace Seva.server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceCategoryController : ControllerBase
    {
        private readonly IServiceCategoryService _service;

        public ServiceCategoryController(IServiceCategoryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceCategoryDto>>> GetCategories([FromQuery] string? search, [FromQuery] bool? isActive)
        {
            return Ok(await _service.GetAllAsync(search, isActive));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceCategoryDto>> GetCategory(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        [HttpPost]
        public async Task<ActionResult<ServiceCategoryDto>> CreateCategory(CreateServiceCategoryDto dto)
        {
            var category = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, UpdateServiceCategoryDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (!updated) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var toggled = await _service.ToggleStatusAsync(id);
            if (!toggled) return NotFound();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
