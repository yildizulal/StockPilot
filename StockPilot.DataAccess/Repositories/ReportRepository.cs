using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace StockPilot.DataAccess.Repositories
{
    public class ReportRepository
    {
        //INVERTORY REPORT

        public List<InventoryReport> GetInventoryReport() {
            List<InventoryReport> reports = new();

            using SqlConnection connection = DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                    SELECT 
                    p.Id,
                    p.Name,
                    p.Barcode,
                    c.Name AS CategoryName,
                    p.StockQuantity,
                    p.MinimumStockLevel,
                    p.PurchasePrice,
                    p.SalePrice,

                    CAST(p.StockQuantity AS DECIMAL(18,2))
                        * p.PurchasePrice AS StockValue,

                    CAST(p.StockQuantity AS DECIMAL(18,2))
                        * p.SalePrice AS PotentialRevenue,

                    CASE
                        WHEN p.StockQuantity = 0
                            THEN 'Out of Stock'

                        WHEN p.StockQuantity <= p.MinimumStockLevel
                            THEN 'Critical'

                        ELSE 'Available'
                    END AS StockStatus

                FROM Products p

                INNER JOIN Categories c
                    ON p.CategoryId = c.Id

                WHERE p.IsActive = 1

                ORDER BY p.Name;";

            using SqlCommand command = new(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                reports.Add(new InventoryReport
                {
                    ProductId = reader.GetInt32(0),

                    ProductName = reader.GetString(1),

                    Barcode = reader.GetString(2),

                    CategoryName = reader.GetString(3),

                    StockQuantity = reader.GetInt32(4),

                    MinimumStockLevel = reader.GetInt32(5),

                    PurchasePrice = reader.GetDecimal(6),

                    SalePrice = reader.GetDecimal(7),

                    StockValue = reader.GetDecimal(8),

                    PotentialRevenue = reader.GetDecimal(9),

                    StockStatus = reader.GetString(10)
                });
            }

            return reports;
        }

        // CRITICAL STOCK REPORT 

        public List<InventoryReport> GetCriticalStockReport()
        {
            return GetInventoryReport().FindAll(p => p.StockQuantity <= p.MinimumStockLevel);
        }

        // CATEGORY REPORT 

        public List<CategoryReport> GetCategoryReport() {
            List<CategoryReport> reports = new();

            using SqlConnection connection = DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    c.Id,
                    c.Name,

                    COUNT(p.Id) AS ProductCount,

                    ISNULL(SUM(
                        CAST(p.StockQuantity AS BIGINT)
                    ), 0) AS TotalStockQuantity,

                    ISNULL(SUM(
                        CAST(p.StockQuantity AS DECIMAL(18,2))
                        * p.PurchasePrice
                    ), 0) AS TotalStockValue,

                    ISNULL(SUM(
                        CAST(p.StockQuantity AS DECIMAL(18,2))
                        * p.SalePrice
                    ), 0) AS PotentialRevenue

                FROM Categories c

                LEFT JOIN Products p
                    ON p.CategoryId = c.Id
                    AND p.IsActive = 1

                WHERE c.IsActive = 1

                GROUP BY c.Id, c.Name

                ORDER BY c.Name;
            ";

            using SqlCommand command = new(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                reports.Add(new CategoryReport
                {
                    CategoryId = reader.GetInt32(0),

                    CategoryName = reader.GetString(1),

                    ProductCount = reader.GetInt32(2),

                    TotalStockQuantity =
                        checked((int)reader.GetInt64(3)),

                    TotalStockValue = reader.GetDecimal(4),

                    PotentialRevenue = reader.GetDecimal(5)
                });
            }

            return reports;
        }

        // STOCK MOVEMENT REPORT
        
        public List<StockMovementReport> GetStockMovementReport(
            DateTime startDate,
            DateTime endDate
            )
        {
            List<StockMovementReport> reports = new();

            using SqlConnection connection = DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    sm.Id,
                    p.Name AS ProductName,
                    c.Name AS CategoryName,
                    sm.MovementType,
                    sm.Quantity,
                    sm.Description,
                    sm.CreatedAt

                FROM StockMovements sm

                INNER JOIN Products p
                    ON sm.ProductId = p.Id

                INNER JOIN Categories c
                    ON p.CategoryId = c.Id

                WHERE sm.CreatedAt >= @StartDate
                  AND sm.CreatedAt < @EndDate

                ORDER BY sm.CreatedAt DESC, sm.Id DESC;
            ";

            using SqlCommand command = new(query, connection);

            command.Parameters.Add(
                "@StartDate",
                SqlDbType.DateTime2).Value = startDate;

            command.Parameters.Add(
                "@EndDate",
                SqlDbType.DateTime2).Value = endDate;

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                reports.Add(new StockMovementReport
                {
                    MovementId = reader.GetInt32(0),

                    ProductName = reader.GetString(1),

                    CategoryName = reader.GetString(2),

                    MovementType = reader.GetString(3),

                    Quantity = reader.GetInt32(4),

                    Description = reader.IsDBNull(5)
                        ? string.Empty
                        : reader.GetString(5),

                    CreatedAt = reader.GetDateTime(6)
                });
            }

            return reports;
        }

        // =========================================
        // SALES REPORT
        // =========================================

        public List<SalesReport> GetSalesReport(
            DateTime startDate,
            DateTime endDate,
            int? customerId = null)
        {
            List<SalesReport> reports = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
        SELECT
            s.SaleId,
            s.CustomerId,
            c.FullName AS CustomerName,
            s.SaleDate,
            s.TotalAmount,
            s.Status
        FROM dbo.Sales s

        INNER JOIN dbo.Customers c
            ON s.CustomerId = c.CustomerId

        WHERE s.SaleDate >= @StartDate
          AND s.SaleDate < @EndDate
          AND (@CustomerId IS NULL
               OR s.CustomerId = @CustomerId)

        ORDER BY s.SaleDate DESC, s.SaleId DESC;
    ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@StartDate",
                SqlDbType.DateTime2).Value = startDate;

            command.Parameters.Add(
                "@EndDate",
                SqlDbType.DateTime2).Value = endDate;

            command.Parameters.Add(
                "@CustomerId",
                SqlDbType.Int).Value =
                customerId.HasValue
                    ? customerId.Value
                    : DBNull.Value;

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                reports.Add(new SalesReport
                {
                    SaleId = reader.GetInt32(0),

                    CustomerId = reader.GetInt32(1),

                    CustomerName = reader.GetString(2),

                    SaleDate = reader.GetDateTime(3),

                    TotalAmount = reader.GetDecimal(4),

                    Status = reader.GetString(5)
                });
            }

            return reports;
        }
    }
}
