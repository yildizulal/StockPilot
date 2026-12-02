using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Entities.Models
{
    public class CategoryDistribution
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int ProductCount { get; set; }
    }
}
