using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Entities.Models
{
    public class CategoryReport
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public int ProductCount { get; set; }

        public int TotalStockQuantity { get; set; }

        public decimal TotalStockValue { get; set; }

        public decimal PotentialRevenue { get; set; }
    }
}
