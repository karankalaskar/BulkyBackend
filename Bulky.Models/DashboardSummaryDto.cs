using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bulky.Models
{
    public class DashboardSummaryDto
    {
        public int TotalProducts { get; set; }
        public int TotalStock { get; set; }
        public int TotalSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int LowStockCount { get; set; }
    }
}
