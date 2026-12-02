using StockPilot.DataAccess.Repositories;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StockPilot.Business.Services
{
    public class ReportService
    {
        private readonly ReportRepository _repository;

        public ReportService()
        {
            _repository = new ReportRepository();
        }

        //INVENTORY REPORT 

        public List<InventoryReport> GetInventoryReport()
        {
            return _repository.GetInventoryReport();
        }

        //CRITICAL STOCK REPORT

        public List<InventoryReport> GetCriticalStockReport()
        {
            return _repository.GetCriticalStockReport();

        }

        //CATEGORY REPORT 

        public List<CategoryReport> GetCategoryReport()
        {
            return _repository.GetCategoryReport();
        }

        //STOCK MOVEMENT REPORT

        public List<StockMovementReport> GetStockMovementReport(DateTime startDate,
            DateTime endDate)
        {
            // VALIDATE DATE RANGE

            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date.");
            }

            // 2. PREVENT ENREASONABLY LARGE DATE RANGES

            if ((endDate.Date - startDate.Date).TotalDays > 3650)
            {
                throw new ArgumentException(
                    "Date range cannot exceed 10 years.");
            }

            // 3. CREATE LOCAL DATE BOUNDARIES

            DateTime localStart = DateTime.SpecifyKind(
                startDate.Date,
                DateTimeKind.Unspecified);

            DateTime localEndExclusive = DateTime.SpecifyKind(
                endDate.Date.AddDays(1),
                DateTimeKind.Unspecified);

            // 4. CONVERT LOCAL BOUNDARIES TO UTC

            DateTime utcStart =
                TimeZoneInfo.ConvertTimeToUtc(
                    localStart,
                    TimeZoneInfo.Local);

            DateTime utcEndExclusive =
                TimeZoneInfo.ConvertTimeToUtc(
                    localEndExclusive,
                    TimeZoneInfo.Local);

            // 5. GET REPORT

            return _repository.GetStockMovementReport(
                utcStart,
                utcEndExclusive);
        }

        // =========================================
        // SALES REPORT
        // =========================================

        public List<SalesReport> GetSalesReport(
            DateTime startDate,
            DateTime endDate,
            int? customerId = null)
        {
            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date.");
            }

            if ((endDate.Date - startDate.Date).TotalDays > 3650)
            {
                throw new ArgumentException(
                    "Date range cannot exceed 10 years.");
            }

            DateTime localStart = DateTime.SpecifyKind(
                startDate.Date,
                DateTimeKind.Unspecified);

            DateTime localEndExclusive = DateTime.SpecifyKind(
                endDate.Date.AddDays(1),
                DateTimeKind.Unspecified);

            DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(
                localStart,
                TimeZoneInfo.Local);

            DateTime utcEndExclusive = TimeZoneInfo.ConvertTimeToUtc(
                localEndExclusive,
                TimeZoneInfo.Local);

            return _repository.GetSalesReport(
                utcStart,
                utcEndExclusive,
                customerId);
        }
    }
}
