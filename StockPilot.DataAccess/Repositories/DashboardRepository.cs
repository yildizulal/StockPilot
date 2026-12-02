using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;

namespace StockPilot.DataAccess.Repositories
{
    public class DashboardRepository
    {
        // =========================================
        // DASHBOARD STATISTICS
        // =========================================

        public DashboardStats GetDashboardStats()
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    -- TOTAL PRODUCTS
                    (SELECT COUNT(*)
                     FROM dbo.Products)
                        AS TotalProducts,

                    -- ACTIVE PRODUCTS
                    (SELECT COUNT(*)
                     FROM dbo.Products
                     WHERE IsActive = 1)
                        AS ActiveProducts,

                    -- ACTIVE CATEGORIES
                    (SELECT COUNT(*)
                     FROM dbo.Categories
                     WHERE IsActive = 1)
                        AS ActiveCategories,

                    -- CRITICAL STOCK
                    (SELECT COUNT(*)
                     FROM dbo.Products
                     WHERE IsActive = 1
                       AND StockQuantity <= MinimumStockLevel)
                        AS CriticalStockProducts,

                    -- TOTAL STOCK VALUE
                    (SELECT ISNULL(
                        SUM(
                            CAST(StockQuantity AS DECIMAL(18,2))
                            * PurchasePrice
                        ), 0)
                     FROM dbo.Products
                     WHERE IsActive = 1)
                        AS TotalStockValue,

                    -- POTENTIAL REVENUE
                    (SELECT ISNULL(
                        SUM(
                            CAST(StockQuantity AS DECIMAL(18,2))
                            * SalePrice
                        ), 0)
                     FROM dbo.Products
                     WHERE IsActive = 1)
                        AS PotentialRevenue,

                    -- TOTAL COMPLETED SALES
                    (SELECT COUNT(*)
                     FROM dbo.Sales
                     WHERE Status = 'Completed')
                        AS TotalSales,

                    -- TOTAL SALES REVENUE
                    (SELECT ISNULL(SUM(TotalAmount), 0)
                     FROM dbo.Sales
                     WHERE Status = 'Completed')
                        AS TotalSalesRevenue,

                    -- TODAY'S SALES (UTC)
                    (SELECT COUNT(*)
                     FROM dbo.Sales
                     WHERE Status = 'Completed'
                       AND SaleDate >= CONVERT(
                           DATE, SYSUTCDATETIME()
                       )
                       AND SaleDate < DATEADD(
                           DAY,
                           1,
                           CONVERT(DATE, SYSUTCDATETIME())
                       ))
                        AS TodaySales;
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return new DashboardStats
                {
                    TotalProducts = reader.GetInt32(0),

                    ActiveProducts = reader.GetInt32(1),

                    ActiveCategories = reader.GetInt32(2),

                    CriticalStockProducts = reader.GetInt32(3),

                    TotalStockValue = reader.GetDecimal(4),

                    PotentialRevenue = reader.GetDecimal(5),

                    TotalSales = reader.GetInt32(6),

                    TotalSalesRevenue = reader.GetDecimal(7),

                    TodaySales = reader.GetInt32(8)
                };
            }

            return new DashboardStats();
        }

        // =========================================
        // CATEGORY DISTRIBUTION
        // =========================================

        public List<CategoryDistribution> GetCategoryDistribution()
        {
            List<CategoryDistribution> result = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    c.Id,
                    c.Name,
                    COUNT(p.Id) AS ProductCount
                FROM dbo.Categories c
                LEFT JOIN dbo.Products p
                    ON p.CategoryId = c.Id
                    AND p.IsActive = 1
                WHERE c.IsActive = 1
                GROUP BY c.Id, c.Name
                ORDER BY ProductCount DESC, c.Name;
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                result.Add(new CategoryDistribution
                {
                    CategoryId = reader.GetInt32(0),
                    CategoryName = reader.GetString(1),
                    ProductCount = reader.GetInt32(2)
                });
            }

            return result;
        }

        // =========================================
        // CRITICAL STOCK PRODUCTS
        // =========================================

        public List<Product> GetCriticalStockProducts()
        {
            List<Product> products = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    p.Id,
                    p.Name,
                    p.Barcode,
                    p.PurchasePrice,
                    p.SalePrice,
                    p.StockQuantity,
                    p.MinimumStockLevel,
                    p.CategoryId,
                    c.Name AS CategoryName,
                    p.CreatedAt,
                    p.IsActive
                FROM dbo.Products p
                INNER JOIN dbo.Categories c
                    ON p.CategoryId = c.Id
                WHERE p.IsActive = 1
                  AND p.StockQuantity <= p.MinimumStockLevel
                ORDER BY p.StockQuantity ASC, p.Name;
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Barcode = reader.GetString(2),
                    PurchasePrice = reader.GetDecimal(3),
                    SalePrice = reader.GetDecimal(4),
                    StockQuantity = reader.GetInt32(5),
                    MinimumStockLevel = reader.GetInt32(6),
                    CategoryId = reader.GetInt32(7),
                    CategoryName = reader.GetString(8),
                    CreatedAt = reader.GetDateTime(9),
                    IsActive = reader.GetBoolean(10)
                });
            }

            return products;
        }
    }
}