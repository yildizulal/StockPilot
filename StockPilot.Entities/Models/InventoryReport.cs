using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Entities.Models
{
    public class InventoryReport
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public string Barcode { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public int StockQuantity { get; set; }

        public int MinimumStockLevel { get; set; }

        public decimal PurchasePrice { get; set; }

        public decimal SalePrice { get; set; }

        public decimal StockValue { get; set; }

        public decimal PotentialRevenue { get; set; }

        public string StockStatus { get; set; } = string.Empty;

    }
}
