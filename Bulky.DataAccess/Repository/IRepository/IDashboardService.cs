using Bulky.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Repository.IRepository
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetSummaryAsync(int lowStockThreshold = 10);
        Task<PagedResult<ProductInventoryDto>> GetProductsAsync(
            int page = 1, int pageSize = 20, string? search = null,
            string? sortBy = null, string sortDir = "asc", int lowStockThreshold = 10);
    }
}
