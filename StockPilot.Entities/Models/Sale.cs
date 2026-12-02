using System;
using System.Collections.Generic;
using System.Net.ServerSentEvents;

namespace StockPilot.Entities.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Completed";

        public DateTime CreatedAt { get; set; }

        public List<SaleItem> Items { get; set; } = new();
    }
}