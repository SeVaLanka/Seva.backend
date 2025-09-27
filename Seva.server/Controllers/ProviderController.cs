using Microsoft.AspNetCore.Mvc;
using Seva.server.Interfaces;
using Seva.server.DTOs;

namespace Seva.server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProviderController : ControllerBase
    {
        private readonly IProviderService _providerService;

        public ProviderController(IProviderService providerService)
        {
            _providerService = providerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProviderDto>>> GetProviders()
        {
            var providers = await _providerService.GetAllProvidersAsync();

            return Ok(providers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProviderDto>> GetProvider(int id)
        {
            var provider = await _providerService.GetProviderByIdAsync(id);
            if (provider == null) return NotFound();
            return Ok(provider);
        }
    }
}
