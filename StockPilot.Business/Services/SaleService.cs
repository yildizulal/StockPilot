using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StockPilot.Business.Services
{
    public class SaleService
    {
        private readonly SaleRepository _repository = new();

        public int CreateSale(Sale sale)
        {
            ArgumentNullException.ThrowIfNull(sale);

            if (sale.CustomerId <= 0)
            {
                throw new ArgumentException(
                    "Please select a customer.");
            }

            if (sale.Items == null || sale.Items.Count == 0)
            {
                throw new ArgumentException(
                    "Please add at least one product.");
            }

            if (sale.Items.Any(i =>
                i.ProductId <= 0 || i.Quantity <= 0))
            {
                throw new ArgumentException(
                    "Products and quantities must be valid.");
            }

            if (sale.Items
                .GroupBy(i => i.ProductId)
                .Any(g => g.Count() > 1))
            {
                throw new ArgumentException(
                    "Duplicate products are not allowed. " +
                    "Please combine their quantities.");
            }

            return _repository.CreateSale(sale);
        }

        public List<Sale> GetAllSales()
        {
            return _repository.GetAllSales();
        }

        public List<SaleItem> GetSaleItems(int saleId)
        {
            if (saleId <= 0)
            {
                throw new ArgumentException(
                    "Invalid sale ID.");
            }

            return _repository.GetSaleItems(saleId);
        }

        public decimal GetTotalRevenue()
        {
            return _repository.GetAllSales()
                .Where(s => s.Status == "Completed")
                .Sum(s => s.TotalAmount);
        }

        public int GetTodaySalesCount()
        {
            return _repository.GetAllSales()
                .Count(s =>
                    s.Status == "Completed" &&
                    s.SaleDate.Date == DateTime.UtcNow.Date);
        }

        // =========================================
        // CANCEL SALE
        // =========================================

        public void CancelSale(int saleId)
        {
            if (saleId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid sale.");
            }

            _repository.CancelSale(saleId);
        }
    }
}