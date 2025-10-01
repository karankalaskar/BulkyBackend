using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bulkyweb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = SD.Role_Admin)]    
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        // GET: /api/dashboard/summary
        [HttpGet("summary")]
        public async Task<ActionResult<DashboardSummaryDto>> GetSummary([FromQuery] int lowStockThreshold = 10)
        {
            var dto = await _service.GetSummaryAsync(lowStockThreshold);
            return Ok(dto);
        }
        // GET: /api/dashboard/products?page=1&pageSize=20&search=&sortBy=title&sortDir=asc
        [HttpGet("products")]
        public async Task<ActionResult<PagedResult<ProductInventoryDto>>> GetProducts(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string sortDir = "asc",
            [FromQuery] int lowStockThreshold = 10)
        {
            var dto = await _service.GetProductsAsync(page, pageSize, search, sortBy, sortDir, lowStockThreshold);
            return Ok(dto);
        }
    }
}
