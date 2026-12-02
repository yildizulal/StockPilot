using System;
using System.Collections.Generic;
using System.Text;

namespace StockPilot.Entities.Models
{
    public class StockMovementReport
    {
        public int MovementId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string MovementType { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
