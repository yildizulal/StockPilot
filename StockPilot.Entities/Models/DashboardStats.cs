namespace StockPilot.Entities.Models
{
    public class DashboardStats
    {
        // PRODUCT STATISTICS
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int ActiveCategories { get; set; }
        public int CriticalStockProducts { get; set; }

        // INVENTORY FINANCIAL STATISTICS
        public decimal TotalStockValue { get; set; }
        public decimal PotentialRevenue { get; set; }

        // SALES STATISTICS
        public int TotalSales { get; set; }
        public decimal TotalSalesRevenue { get; set; }
        public int TodaySales { get; set; }
    }
}