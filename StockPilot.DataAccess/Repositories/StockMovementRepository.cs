using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace StockPilot.DataAccess.Repositories
{
    public class StockMovementRepository
    {
        // =========================================
        // STOCK IN / STOCK OUT
        // =========================================

        public void AddStockMovement(StockMovement movement)
        {
            if (movement == null)
            {
                throw new ArgumentNullException(nameof(movement));
            }

            if (movement.ProductId <= 0)
            {
                throw new ArgumentException(
                    "A valid product must be selected.");
            }

            if (movement.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Movement quantity must be greater than zero.");
            }

            if (movement.MovementType != "IN" &&
                movement.MovementType != "OUT")
            {
                throw new ArgumentException(
                    "Movement type must be IN or OUT.");
            }

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            using SqlTransaction transaction =
                connection.BeginTransaction();

            try
            {
                // 1. UPDATE PRODUCT STOCK

                string updateQuery;

                if (movement.MovementType == "IN")
                {
                    updateQuery = @"
                        UPDATE Products
                        SET StockQuantity = StockQuantity + @Quantity
                        WHERE Id = @ProductId
                          AND IsActive = 1;
                    ";
                }
                else if (movement.MovementType == "OUT")
                {
                    updateQuery = @"
                        UPDATE Products
                        SET StockQuantity = StockQuantity - @Quantity
                        WHERE Id = @ProductId
                          AND IsActive = 1
                          AND StockQuantity >= @Quantity;
                    ";
                }
                else
                {
                    throw new ArgumentException(
                        "Invalid movement type.");
                }

                using (SqlCommand updateCommand =
                    new SqlCommand(
                        updateQuery,
                        connection,
                        transaction))
                {
                    updateCommand.Parameters.Add(
                        "@ProductId",
                        SqlDbType.Int).Value = movement.ProductId;

                    updateCommand.Parameters.Add(
                        "@Quantity",
                        SqlDbType.Int).Value = movement.Quantity;

                    int affectedRows =
                        updateCommand.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        throw new InvalidOperationException(
                            "Stock operation failed. " +
                            "Product may be inactive, missing, " +
                            "or stock may be insufficient.");
                    }
                }

                // 2. INSERT MOVEMENT HISTORY

                const string insertQuery = @"
                    INSERT INTO StockMovements
                    (
                        ProductId,
                        MovementType,
                        Quantity,
                        Description
                    )
                    VALUES
                    (
                        @ProductId,
                        @MovementType,
                        @Quantity,
                        @Description
                    );
                ";

                using (SqlCommand insertCommand =
                    new SqlCommand(
                        insertQuery,
                        connection,
                        transaction))
                {
                    insertCommand.Parameters.Add(
                        "@ProductId",
                        SqlDbType.Int).Value = movement.ProductId;

                    insertCommand.Parameters.Add(
                        "@MovementType",
                        SqlDbType.NVarChar,
                        10).Value = movement.MovementType;

                    insertCommand.Parameters.Add(
                        "@Quantity",
                        SqlDbType.Int).Value = movement.Quantity;

                    insertCommand.Parameters.Add(
                        "@Description",
                        SqlDbType.NVarChar,
                        500).Value =
                            string.IsNullOrWhiteSpace(
                                movement.Description)
                            ? DBNull.Value
                            : movement.Description;

                    insertCommand.ExecuteNonQuery();
                }

                // 3. COMMIT

                transaction.Commit();
            }
            catch
            {
                // 4. ROLLBACK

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
        // GET ALL MOVEMENTS
        // =========================================

        public List<StockMovement> GetAllMovements()
        {
            List<StockMovement> movements = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    sm.Id,
                    sm.ProductId,
                    p.Name AS ProductName,
                    sm.MovementType,
                    sm.Quantity,
                    sm.Description,
                    sm.CreatedAt
                FROM StockMovements sm
                INNER JOIN Products p
                    ON sm.ProductId = p.Id
                ORDER BY sm.CreatedAt DESC, sm.Id DESC;
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                movements.Add(MapMovement(reader));
            }

            return movements;
        }

        // =========================================
        // GET MOVEMENTS BY PRODUCT
        // =========================================

        public List<StockMovement> GetMovementsByProduct(
            int productId)
        {
            List<StockMovement> movements = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT
                    sm.Id,
                    sm.ProductId,
                    p.Name AS ProductName,
                    sm.MovementType,
                    sm.Quantity,
                    sm.Description,
                    sm.CreatedAt
                FROM StockMovements sm
                INNER JOIN Products p
                    ON sm.ProductId = p.Id
                WHERE sm.ProductId = @ProductId
                ORDER BY sm.CreatedAt DESC, sm.Id DESC;
            ";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add(
                "@ProductId",
                SqlDbType.Int).Value = productId;

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                movements.Add(MapMovement(reader));
            }

            return movements;
        }

        // =========================================
        // MAP SQL RESULT TO MODEL
        // =========================================

        private static StockMovement MapMovement(
            SqlDataReader reader)
        {
            return new StockMovement
            {
                Id = reader.GetInt32(0),

                ProductId = reader.GetInt32(1),

                ProductName = reader.GetString(2),

                MovementType = reader.GetString(3),

                Quantity = reader.GetInt32(4),

                Description = reader.IsDBNull(5)
                    ? string.Empty
                    : reader.GetString(5),

                CreatedAt = reader.GetDateTime(6)
            };
        }
    }
}