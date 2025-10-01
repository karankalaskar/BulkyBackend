using Bulky.DataAccess.Data;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.DataAccess.Repository
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _db;

        public DashboardService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(int lowStockThreshold = 10)
        {
            var q = _db.Products.AsNoTracking();

            var totalProducts = await q.CountAsync();
            var totalStock = await q.SumAsync(p => p.QuantityAvailable);
            var totalSold = await q.SumAsync(p => p.QuantitySold);

            // revenue here = quantity sold * current price on product
            // (you can switch to OrderDetails later if you prefer)
            var totalRevenue =
                await q.SumAsync(p => (decimal)p.Price * p.QuantitySold);

            var lowStockCount = await q.CountAsync(p => p.QuantityAvailable < lowStockThreshold);

            return new DashboardSummaryDto
            {
                TotalProducts = totalProducts,
                TotalStock = totalStock,
                TotalSold = totalSold,
                TotalRevenue = totalRevenue,
                LowStockCount = lowStockCount
            };
        }

        public async Task<PagedResult<ProductInventoryDto>> GetProductsAsync(
            int page = 1, int pageSize = 20, string? search = null,
            string? sortBy = null, string sortDir = "asc", int lowStockThreshold = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 200);

            var q = _db.Products
                .Include(p => p.Category)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(p =>
                    p.Title.ToLower().Contains(s) ||
                    p.Author.ToLower().Contains(s) ||
                    p.ISBN.ToLower().Contains(s) ||
                    p.Category.Name.ToLower().Contains(s));
            }

            // Sorting
            bool desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);
            q = sortBy?.ToLower() switch
            {
                "title" => desc ? q.OrderByDescending(p => p.Title) : q.OrderBy(p => p.Title),
                "category" => desc ? q.OrderByDescending(p => p.Category.Name) : q.OrderBy(p => p.Category.Name),
                "price" => desc ? q.OrderByDescending(p => p.Price) : q.OrderBy(p => p.Price),
                "sold" => desc ? q.OrderByDescending(p => p.QuantitySold) : q.OrderBy(p => p.QuantitySold),
                "stock" => desc ? q.OrderByDescending(p => p.QuantityAvailable) : q.OrderBy(p => p.QuantityAvailable),
                _ => q.OrderBy(p => p.Id)
            };

            var totalCount = await q.CountAsync();

            var items = await q
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductInventoryDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category.Name,
                    Price = p.Price,
                    QuantityAvailable = p.QuantityAvailable,
                    QuantitySold = p.QuantitySold,
                    Revenue = (decimal)p.Price * p.QuantitySold,
                    ImageUrl = p.ImageUrl,
                    Status = p.QuantityAvailable <= 0 ? "Out of Stock"
                           : p.QuantityAvailable < lowStockThreshold ? "Low Stock"
                           : "In Stock",
                    SoldPercentage = (p.QuantityAvailable + p.QuantitySold) > 0
                        ? Math.Round((double)p.QuantitySold / (p.QuantityAvailable + p.QuantitySold) * 100, 2)
                        : 0
                })
                .ToListAsync();

            return new PagedResult<ProductInventoryDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
