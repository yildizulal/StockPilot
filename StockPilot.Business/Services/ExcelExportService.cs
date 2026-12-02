using ClosedXML.Excel;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StockPilot.Business.Services
{
    public class ExcelExportService
    {
        public void ExportInventory(
            List<InventoryReport> reports,
            string filePath,
            bool criticalOnly = false)
        {
            using XLWorkbook workbook = new();

            var ws = workbook.Worksheets.Add(
                criticalOnly ? "Critical Stock" : "Inventory");

            string[] headers =
            {
                "Product ID",
                "Product Name",
                "Barcode",
                "Category",
                "Stock",
                "Minimum Stock",
                "Purchase Price",
                "Sale Price",
                "Stock Value",
                "Potential Revenue",
                "Stock Status"
            };

            CreateHeader(ws, headers);

            int row = 5;

            foreach (var item in reports)
            {
                ws.Cell(row, 1).Value = item.ProductId;
                ws.Cell(row, 2).Value = item.ProductName;
                ws.Cell(row, 3).Value = item.Barcode;
                ws.Cell(row, 4).Value = item.CategoryName;
                ws.Cell(row, 5).Value = item.StockQuantity;
                ws.Cell(row, 6).Value = item.MinimumStockLevel;
                ws.Cell(row, 7).Value = item.PurchasePrice;
                ws.Cell(row, 8).Value = item.SalePrice;
                ws.Cell(row, 9).Value = item.StockValue;
                ws.Cell(row, 10).Value = item.PotentialRevenue;
                ws.Cell(row, 11).Value = item.StockStatus;

                if (item.StockStatus == "Critical" ||
                    item.StockStatus == "Out of Stock")
                {
                    ws.Range(row, 1, row, 11)
                        .Style.Fill.BackgroundColor =
                            XLColor.FromHtml("#FEE2E2");

                    ws.Cell(row, 11).Style.Font.FontColor =
                        XLColor.FromHtml("#B91C1C");
                }

                row++;
            }

            FormatMoneyColumns(ws, 7, 10, row - 1);

            FinalizeWorksheet(
                ws,
                headers.Length,
                row - 1,
                criticalOnly
                    ? "CRITICAL STOCK REPORT"
                    : "INVENTORY REPORT");

            workbook.SaveAs(filePath);
        }

        // =========================================
        // CATEGORY REPORT
        // =========================================

        public void ExportCategories(
            List<CategoryReport> reports,
            string filePath)
        {
            using XLWorkbook workbook = new();

            var ws = workbook.Worksheets.Add("Categories");

            string[] headers =
            {
                "Category ID",
                "Category Name",
                "Product Count",
                "Total Stock",
                "Total Stock Value",
                "Potential Revenue"
            };

            CreateHeader(ws, headers);

            int row = 5;

            foreach (var item in reports)
            {
                ws.Cell(row, 1).Value = item.CategoryId;
                ws.Cell(row, 2).Value = item.CategoryName;
                ws.Cell(row, 3).Value = item.ProductCount;
                ws.Cell(row, 4).Value = item.TotalStockQuantity;
                ws.Cell(row, 5).Value = item.TotalStockValue;
                ws.Cell(row, 6).Value = item.PotentialRevenue;

                row++;
            }

            FormatMoneyColumns(ws, 5, 6, row - 1);

            FinalizeWorksheet(
                ws,
                headers.Length,
                row - 1,
                "CATEGORY ANALYSIS REPORT");

            workbook.SaveAs(filePath);
        }

        // =========================================
        // STOCK MOVEMENT REPORT
        // =========================================

        public void ExportMovements(
            List<StockMovementReport> reports,
            string filePath)
        {
            using XLWorkbook workbook = new();

            var ws = workbook.Worksheets.Add("Stock Movements");

            string[] headers =
            {
                "Movement ID",
                "Product",
                "Category",
                "Movement Type",
                "Quantity",
                "Description",
                "Date"
            };

            CreateHeader(ws, headers);

            int row = 5;

            foreach (var item in reports)
            {
                ws.Cell(row, 1).Value = item.MovementId;
                ws.Cell(row, 2).Value = item.ProductName;
                ws.Cell(row, 3).Value = item.CategoryName;
                ws.Cell(row, 4).Value = item.MovementType;
                ws.Cell(row, 5).Value = item.Quantity;
                ws.Cell(row, 6).Value = item.Description;

                // SQL Server stores UTC timestamps.
                DateTime utcDate = DateTime.SpecifyKind(
                    item.CreatedAt,
                    DateTimeKind.Utc);

                ws.Cell(row, 7).Value = utcDate.ToLocalTime();

                ws.Cell(row, 7).Style.DateFormat.Format =
                    "dd.MM.yyyy HH:mm";

                if (item.MovementType == "IN")
                {
                    ws.Cell(row, 4).Style.Font.FontColor =
                        XLColor.FromHtml("#15803D");
                }
                else
                {
                    ws.Cell(row, 4).Style.Font.FontColor =
                        XLColor.FromHtml("#DC2626");
                }

                row++;
            }

            FinalizeWorksheet(
                ws,
                headers.Length,
                row - 1,
                "STOCK MOVEMENT REPORT");

            workbook.SaveAs(filePath);
        }

        // =========================================
        // SALES REPORT
        // =========================================

        public void ExportSales(
            List<SalesReport> reports,
            string filePath)
        {
            using XLWorkbook workbook = new();

            var ws = workbook.Worksheets.Add("Sales");

            string[] headers =
            {
        "Sale ID",
        "Customer ID",
        "Customer Name",
        "Sale Date",
        "Total Amount",
        "Status"
    };

            CreateHeader(ws, headers);

            int row = 5;

            foreach (var item in reports)
            {
                ws.Cell(row, 1).Value = item.SaleId;

                ws.Cell(row, 2).Value = item.CustomerId;

                ws.Cell(row, 3).Value = item.CustomerName;

                // SQL Server stores UTC timestamps.
                DateTime utcDate = DateTime.SpecifyKind(
                    item.SaleDate,
                    DateTimeKind.Utc);

                ws.Cell(row, 4).Value = utcDate.ToLocalTime();

                ws.Cell(row, 4).Style.DateFormat.Format =
                    "dd.MM.yyyy HH:mm";

                ws.Cell(row, 5).Value = item.TotalAmount;

                ws.Cell(row, 6).Value = item.Status;

                // STATUS COLORS

                if (item.Status == "Completed")
                {
                    ws.Cell(row, 6).Style.Font.FontColor =
                        XLColor.FromHtml("#15803D");
                }
                else if (item.Status == "Cancelled")
                {
                    ws.Range(row, 1, row, 6)
                        .Style.Fill.BackgroundColor =
                            XLColor.FromHtml("#FEE2E2");

                    ws.Cell(row, 6).Style.Font.FontColor =
                        XLColor.FromHtml("#DC2626");
                }

                row++;
            }

            // TOTAL AMOUNT FORMAT

            FormatMoneyColumns(
                ws,
                5,
                5,
                row - 1);

            // SUMMARY SECTION

            int summaryRow = row + 2;

            int completedSales = reports.Count(
                s => s.Status == "Completed");

            decimal totalRevenue = reports
                .Where(s => s.Status == "Completed")
                .Sum(s => s.TotalAmount);

            ws.Cell(summaryRow, 1).Value =
                "TOTAL SALES";

            ws.Cell(summaryRow, 2).Value =
                completedSales;

            ws.Cell(summaryRow + 1, 1).Value =
                "TOTAL REVENUE";

            ws.Cell(summaryRow + 1, 2).Value =
                totalRevenue;

            ws.Cell(summaryRow + 1, 2)
                .Style.NumberFormat.Format =
                    "#,##0.00 \"TL\"";

            ws.Range(
                summaryRow,
                1,
                summaryRow + 1,
                2)
                .Style.Font.Bold = true;

            ws.Range(
                summaryRow,
                1,
                summaryRow + 1,
                2)
                .Style.Fill.BackgroundColor =
                    XLColor.FromHtml("#EFF6FF");

            // FINAL DESIGN

            FinalizeWorksheet(
                ws,
                headers.Length,
                row - 1,
                "SALES ANALYSIS REPORT");

            workbook.SaveAs(filePath);
        }

        // =========================================
        // HEADER
        // =========================================

        private static void CreateHeader(
            IXLWorksheet ws,
            string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(4, i + 1).Value = headers[i];
            }

            var headerRange =
                ws.Range(4, 1, 4, headers.Length);

            headerRange.Style.Fill.BackgroundColor =
                XLColor.FromHtml("#1E293B");

            headerRange.Style.Font.FontColor =
                XLColor.White;

            headerRange.Style.Font.Bold = true;

            headerRange.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;

            ws.Row(4).Height = 30;
        }

        // =========================================
        // MONEY FORMAT
        // =========================================

        private static void FormatMoneyColumns(
            IXLWorksheet ws,
            int firstColumn,
            int lastColumn,
            int lastRow)
        {
            if (lastRow < 5)
                return;

            for (int col = firstColumn; col <= lastColumn; col++)
            {
                ws.Range(5, col, lastRow, col)
                    .Style.NumberFormat.Format =
                        "#,##0.00 \"TL\"";
            }
        }

        // =========================================
        // FINAL WORKSHEET DESIGN
        // =========================================

        private static void FinalizeWorksheet(
            IXLWorksheet ws,
            int columnCount,
            int lastRow,
            string reportTitle)
        {
            ws.Cell(1, 1).Value = "STOCKPILOT";

            ws.Range(1, 1, 1, columnCount).Merge();

            ws.Cell(1, 1).Style.Font.FontSize = 20;
            ws.Cell(1, 1).Style.Font.Bold = true;

            ws.Cell(1, 1).Style.Font.FontColor =
                XLColor.FromHtml("#2563EB");

            ws.Row(1).Height = 35;

            ws.Cell(2, 1).Value = reportTitle;

            ws.Range(2, 1, 2, columnCount).Merge();

            ws.Cell(2, 1).Style.Font.FontSize = 13;
            ws.Cell(2, 1).Style.Font.Bold = true;

            ws.Cell(3, 1).Value =
                $"Generated: {DateTime.Now:dd.MM.yyyy HH:mm}";

            ws.Range(3, 1, 3, columnCount).Merge();

            ws.Cell(3, 1).Style.Font.FontColor =
                XLColor.FromHtml("#64748B");

            // AUTO WIDTH

            ws.Columns(1, columnCount)
                .AdjustToContents();

            // FILTERS

            if (lastRow >= 5)
            {
                ws.Range(4, 1, lastRow, columnCount)
                    .SetAutoFilter();
            }

            // FREEZE HEADER

            ws.SheetView.FreezeRows(4);

            // GENERAL STYLE

            ws.Style.Font.FontName = "Aptos";

            ws.Style.Alignment.Vertical =
                XLAlignmentVerticalValues.Center;
        }
    }
}