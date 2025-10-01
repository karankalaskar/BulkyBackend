using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.Models
{
    public class ProductInventoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public int QuantityAvailable { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
        public string? ImageUrl { get; set; }
        public string Status { get; set; } = "";     // In Stock / Low Stock / Out of Stock
        public double SoldPercentage { get; set; }   // 0–100
    }
}
