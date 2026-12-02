using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace StockPilot.DataAccess.Repositories
{
    public class SaleRepository
    {
        // =========================================
        // CREATE SALE
        // =========================================

        public int CreateSale(Sale sale)
        {
            ArgumentNullException.ThrowIfNull(sale);

            if (sale.CustomerId <= 0)
                throw new ArgumentException("Invalid customer.");

            if (sale.Items == null || sale.Items.Count == 0)
                throw new ArgumentException("Sale must contain at least one item.");

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // 1. VALIDATE CUSTOMER

                const string customerQuery = """
                    SELECT COUNT(1)
                    FROM dbo.Customers
                    WHERE CustomerId = @CustomerId
                      AND IsActive = 1;
                    """;

                using (SqlCommand command =
                    new(customerQuery, connection, transaction))
                {
                    command.Parameters.Add(
                        "@CustomerId", SqlDbType.Int).Value =
                        sale.CustomerId;

                    int customerExists =
                        Convert.ToInt32(command.ExecuteScalar());

                    if (customerExists == 0)
                    {
                        throw new InvalidOperationException(
                            "Customer not found or inactive.");
                    }
                }

                // 2. PREPARE ITEMS WITH CURRENT PRICES

                List<SaleItem> preparedItems = new();
                decimal totalAmount = 0;

                HashSet<int> productIds = new();

                foreach (SaleItem item in sale.Items)
                {
                    if (item.ProductId <= 0 || item.Quantity <= 0)
                    {
                        throw new ArgumentException(
                            "Invalid product or quantity.");
                    }

                    if (!productIds.Add(item.ProductId))
                    {
                        throw new ArgumentException(
                            "The same product cannot appear twice in a sale.");
                    }

                    const string productQuery = """
                        SELECT Name, SalePrice, StockQuantity
                        FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                        WHERE Id = @ProductId
                          AND IsActive = 1;
                        """;

                    using SqlCommand productCommand =
                        new(productQuery, connection, transaction);

                    productCommand.Parameters.Add(
                        "@ProductId", SqlDbType.Int).Value =
                        item.ProductId;

                    using SqlDataReader reader =
                        productCommand.ExecuteReader();

                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            $"Product #{item.ProductId} not found or inactive.");
                    }

                    string productName = reader.GetString(0);
                    decimal unitPrice = reader.GetDecimal(1);
                    int availableStock = reader.GetInt32(2);

                    reader.Close();

                    if (availableStock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Insufficient stock for {productName}. " +
                            $"Available: {availableStock}.");
                    }

                    decimal lineTotal = checked(unitPrice * item.Quantity);
                    totalAmount = checked(totalAmount + lineTotal);

                    preparedItems.Add(new SaleItem
                    {
                        ProductId = item.ProductId,
                        ProductName = productName,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice
                    });
                }

                // 3. INSERT SALE

                const string saleQuery = """
                    INSERT INTO dbo.Sales
                    (
                        CustomerId,
                        TotalAmount,
                        Status
                    )
                    OUTPUT INSERTED.SaleId
                    VALUES
                    (
                        @CustomerId,
                        @TotalAmount,
                        'Completed'
                    );
                    """;

                int saleId;

                using (SqlCommand command =
                    new(saleQuery, connection, transaction))
                {
                    command.Parameters.Add(
                        "@CustomerId", SqlDbType.Int).Value =
                        sale.CustomerId;

                    SqlParameter amountParameter =
                        command.Parameters.Add(
                            "@TotalAmount", SqlDbType.Decimal);

                    amountParameter.Precision = 18;
                    amountParameter.Scale = 2;
                    amountParameter.Value = totalAmount;

                    saleId = Convert.ToInt32(
                        command.ExecuteScalar());
                }

                // 4. INSERT ITEMS + UPDATE STOCK + MOVEMENTS

                foreach (SaleItem item in preparedItems)
                {
                    const string itemQuery = """
                        INSERT INTO dbo.SaleItems
                        (
                            SaleId,
                            ProductId,
                            Quantity,
                            UnitPrice
                        )
                        VALUES
                        (
                            @SaleId,
                            @ProductId,
                            @Quantity,
                            @UnitPrice
                        );
                        """;

                    using (SqlCommand command =
                        new(itemQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@SaleId", SqlDbType.Int).Value = saleId;

                        command.Parameters.Add(
                            "@ProductId", SqlDbType.Int).Value =
                            item.ProductId;

                        command.Parameters.Add(
                            "@Quantity", SqlDbType.Int).Value =
                            item.Quantity;

                        SqlParameter priceParameter =
                            command.Parameters.Add(
                                "@UnitPrice", SqlDbType.Decimal);

                        priceParameter.Precision = 18;
                        priceParameter.Scale = 2;
                        priceParameter.Value = item.UnitPrice;

                        command.ExecuteNonQuery();
                    }

                    const string stockQuery = """
                        UPDATE dbo.Products
                        SET StockQuantity = StockQuantity - @Quantity
                        WHERE Id = @ProductId
                          AND IsActive = 1
                          AND StockQuantity >= @Quantity;
                        """;

                    using (SqlCommand command =
                        new(stockQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@ProductId", SqlDbType.Int).Value =
                            item.ProductId;

                        command.Parameters.Add(
                            "@Quantity", SqlDbType.Int).Value =
                            item.Quantity;

                        int affected = command.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new InvalidOperationException(
                                $"Stock update failed for {item.ProductName}.");
                        }
                    }

                    const string movementQuery = """
                        INSERT INTO dbo.StockMovements
                        (
                            ProductId,
                            MovementType,
                            Quantity,
                            Description
                        )
                        VALUES
                        (
                            @ProductId,
                            'OUT',
                            @Quantity,
                            @Description
                        );
                        """;

                    using (SqlCommand command =
                        new(movementQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@ProductId", SqlDbType.Int).Value =
                            item.ProductId;

                        command.Parameters.Add(
                            "@Quantity", SqlDbType.Int).Value =
                            item.Quantity;

                        command.Parameters.Add(
                            "@Description",
                            SqlDbType.NVarChar,
                            500).Value =
                            $"Sale #{saleId} - {item.ProductName}";

                        command.ExecuteNonQuery();
                    }
                }

                // 5. COMMIT

                transaction.Commit();

                return saleId;
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Connection may already be unavailable.
                }

                throw;
            }
        }

        // =========================================
        // GET SALES HISTORY
        // =========================================

        public List<Sale> GetAllSales()
        {
            List<Sale> sales = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                SELECT
                    s.SaleId,
                    s.CustomerId,
                    c.FullName,
                    s.SaleDate,
                    s.TotalAmount,
                    s.Status,
                    s.CreatedAt
                FROM dbo.Sales s
                INNER JOIN dbo.Customers c
                    ON s.CustomerId = c.CustomerId
                ORDER BY s.SaleDate DESC, s.SaleId DESC;
                """;

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                sales.Add(new Sale
                {
                    SaleId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    SaleDate = reader.GetDateTime(3),
                    TotalAmount = reader.GetDecimal(4),
                    Status = reader.GetString(5),
                    CreatedAt = reader.GetDateTime(6)
                });
            }

            return sales;
        }

        // =========================================
        // GET SALE DETAILS
        // =========================================

        public List<SaleItem> GetSaleItems(int saleId)
        {
            List<SaleItem> items = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                SELECT
                    si.SaleItemId,
                    si.SaleId,
                    si.ProductId,
                    p.Name,
                    si.Quantity,
                    si.UnitPrice
                FROM dbo.SaleItems si
                INNER JOIN dbo.Products p
                    ON si.ProductId = p.Id
                WHERE si.SaleId = @SaleId
                ORDER BY si.SaleItemId;
                """;

            using SqlCommand command = new(query, connection);

            command.Parameters.Add(
                "@SaleId", SqlDbType.Int).Value = saleId;

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                items.Add(new SaleItem
                {
                    SaleItemId = reader.GetInt32(0),
                    SaleId = reader.GetInt32(1),
                    ProductId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetInt32(4),
                    UnitPrice = reader.GetDecimal(5)
                });
            }

            return items;
        }

        // =========================================
        // CANCEL SALE + RESTORE STOCK
        // =========================================

        public void CancelSale(int saleId)
        {
            if (saleId <= 0)
                throw new ArgumentException("Invalid sale ID.");

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction(IsolationLevel.Serializable);

            try
            {
                // 1. LOCK AND VALIDATE SALE

                const string saleQuery = """
            SELECT Status
            FROM dbo.Sales WITH (UPDLOCK, HOLDLOCK)
            WHERE SaleId = @SaleId;
            """;

                string status;

                using (SqlCommand command =
                    new(saleQuery, connection, transaction))
                {
                    command.Parameters.Add(
                        "@SaleId", SqlDbType.Int).Value = saleId;

                    object? result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new InvalidOperationException(
                            "Sale not found.");
                    }

                    status = Convert.ToString(result)!;
                }

                if (status != "Completed")
                {
                    throw new InvalidOperationException(
                        "Only completed sales can be cancelled.");
                }

                // 2. GET SALE ITEMS

                const string itemsQuery = """
            SELECT ProductId, Quantity
            FROM dbo.SaleItems
            WHERE SaleId = @SaleId
            ORDER BY ProductId;
            """;

                List<(int ProductId, int Quantity)> items = new();

                using (SqlCommand command =
                    new(itemsQuery, connection, transaction))
                {
                    command.Parameters.Add(
                        "@SaleId", SqlDbType.Int).Value = saleId;

                    using SqlDataReader reader =
                        command.ExecuteReader();

                    while (reader.Read())
                    {
                        items.Add((
                            reader.GetInt32(0),
                            reader.GetInt32(1)
                        ));
                    }
                }

                if (items.Count == 0)
                {
                    throw new InvalidOperationException(
                        "Sale has no items. Cancellation aborted.");
                }

                // 3. RESTORE PRODUCT STOCK

                const string stockQuery = """
            UPDATE dbo.Products
            SET StockQuantity = StockQuantity + @Quantity
            WHERE Id = @ProductId;
            """;

                const string movementQuery = """
            INSERT INTO dbo.StockMovements
            (
                ProductId,
                MovementType,
                Quantity,
                Description
            )
            VALUES
            (
                @ProductId,
                'IN',
                @Quantity,
                @Description
            );
            """;

                foreach (var item in items)
                {
                    using (SqlCommand command =
                        new(stockQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@ProductId", SqlDbType.Int).Value =
                            item.ProductId;

                        command.Parameters.Add(
                            "@Quantity", SqlDbType.Int).Value =
                            item.Quantity;

                        int affected = command.ExecuteNonQuery();

                        if (affected != 1)
                        {
                            throw new InvalidOperationException(
                                $"Stock restoration failed for product #{item.ProductId}.");
                        }
                    }

                    using (SqlCommand command =
                        new(movementQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@ProductId", SqlDbType.Int).Value =
                            item.ProductId;

                        command.Parameters.Add(
                            "@Quantity", SqlDbType.Int).Value =
                            item.Quantity;

                        command.Parameters.Add(
                            "@Description",
                            SqlDbType.NVarChar,
                            500).Value =
                            $"Sale #{saleId} cancelled - Stock restored";

                        command.ExecuteNonQuery();
                    }
                }

                // 4. UPDATE SALE STATUS

                const string updateSaleQuery = """
            UPDATE dbo.Sales
            SET Status = 'Cancelled'
            WHERE SaleId = @SaleId
              AND Status = 'Completed';
            """;

                using (SqlCommand command =
                    new(updateSaleQuery, connection, transaction))
                {
                    command.Parameters.Add(
                        "@SaleId", SqlDbType.Int).Value = saleId;

                    int affected = command.ExecuteNonQuery();

                    if (affected != 1)
                    {
                        throw new InvalidOperationException(
                            "Sale cancellation failed.");
                    }
                }

                // 5. COMMIT TRANSACTION

                transaction.Commit();
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch
                {
                    // Connection may already be unavailable.
                }

                throw;
            }
        }
    }
}