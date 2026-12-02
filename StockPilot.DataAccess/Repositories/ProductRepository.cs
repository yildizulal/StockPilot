using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System.Data;

namespace StockPilot.DataAccess.Repositories
{
    public class ProductRepository
    {
        // ==========================================
        // GET ALL PRODUCTS
        // ==========================================

        public List<Product> GetAll()
        {
            List<Product> products = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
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
                FROM Products p
                INNER JOIN Categories c
                    ON p.CategoryId = c.Id
                ORDER BY p.Id DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                Product product = new Product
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
                };

                products.Add(product);
            }

            return products;
        }

        // ==========================================
        // GET PRODUCT BY ID
        // ==========================================

        public Product? GetById(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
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
                FROM Products p
                INNER JOIN Categories c
                    ON p.CategoryId = c.Id
                WHERE p.Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            using SqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return new Product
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
                };
            }

            return null;
        }

        // ==========================================
        // ADD PRODUCT
        // ==========================================

        public int Add(Product product)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();
            using SqlTransaction transaction = connection.BeginTransaction();

            string query = @"
                INSERT INTO Products
                (
                    Name,
                    Barcode,
                    PurchasePrice,
                    SalePrice,
                    StockQuantity,
                    MinimumStockLevel,
                    CategoryId,
                    IsActive
                )
                OUTPUT INSERTED.Id
                VALUES
                (
                    @Name,
                    @Barcode,
                    @PurchasePrice,
                    @SalePrice,
                    @StockQuantity,
                    @MinimumStockLevel,
                    @CategoryId,
                    @IsActive
                )";

            using SqlCommand command =
                new SqlCommand(query, connection, transaction);

            AddProductParameters(command, product);

            int id = Convert.ToInt32(command.ExecuteScalar());
            if (product.StockQuantity > 0)
            {
                using SqlCommand movement = new(@"INSERT INTO dbo.StockMovements
                    (ProductId, MovementType, Quantity, Description)
                    VALUES (@Id, 'IN', @Quantity, 'Opening stock');", connection, transaction);
                movement.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                movement.Parameters.Add("@Quantity", SqlDbType.Int).Value = product.StockQuantity;
                movement.ExecuteNonQuery();
            }
            transaction.Commit();
            return id;
        }

        // ==========================================
        // UPDATE PRODUCT
        // ==========================================

        public bool Update(Product product)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                UPDATE Products
                SET
                    Name = @Name,
                    Barcode = @Barcode,
                    PurchasePrice = @PurchasePrice,
                    SalePrice = @SalePrice,
                    MinimumStockLevel = @MinimumStockLevel,
                    CategoryId = @CategoryId,
                    IsActive = @IsActive
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            AddProductParameters(command, product);

            command.Parameters.Add("@Id", SqlDbType.Int)
                .Value = product.Id;

            return command.ExecuteNonQuery() > 0;
        }

        // ==========================================
        // DEACTIVATE PRODUCT
        // ==========================================

        public bool Deactivate(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                UPDATE Products
                SET IsActive = 0
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return command.ExecuteNonQuery() > 0;
        }

        // ==========================================
        // ACTIVATE PRODUCT
        // ==========================================

        public bool Activate(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                UPDATE Products
                SET IsActive = 1
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return command.ExecuteNonQuery() > 0;
        }

        // ==========================================
        // BARCODE EXISTS
        // ==========================================

        public bool ExistsByBarcode(
            string barcode,
            int? excludeId = null)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
                SELECT COUNT(1)
                FROM Products
                WHERE Barcode = @Barcode
                AND (@ExcludeId IS NULL OR Id <> @ExcludeId)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50)
                .Value = barcode;

            command.Parameters.Add("@ExcludeId", SqlDbType.Int)
                .Value = excludeId.HasValue
                    ? excludeId.Value
                    : DBNull.Value;

            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        // ==========================================
        // CRITICAL STOCK PRODUCTS
        // ==========================================

        public List<Product> GetCriticalStockProducts()
        {
            return GetAll()
                .Where(p =>
                    p.IsActive &&
                    p.StockQuantity <= p.MinimumStockLevel)
                .ToList();
        }

        // ==========================================
        // COMMON SQL PARAMETERS
        // ==========================================

        private void AddProductParameters(
            SqlCommand command,
            Product product)
        {
            command.Parameters.Add("@Name", SqlDbType.NVarChar, 200)
                .Value = product.Name;

            command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50)
                .Value = product.Barcode;

            SqlParameter purchasePrice =
                command.Parameters.Add(
                    "@PurchasePrice", SqlDbType.Decimal);

            purchasePrice.Precision = 18;
            purchasePrice.Scale = 2;
            purchasePrice.Value = product.PurchasePrice;

            SqlParameter salePrice =
                command.Parameters.Add(
                    "@SalePrice", SqlDbType.Decimal);

            salePrice.Precision = 18;
            salePrice.Scale = 2;
            salePrice.Value = product.SalePrice;

            command.Parameters.Add("@StockQuantity", SqlDbType.Int)
                .Value = product.StockQuantity;

            command.Parameters.Add("@MinimumStockLevel", SqlDbType.Int)
                .Value = product.MinimumStockLevel;

            command.Parameters.Add("@CategoryId", SqlDbType.Int)
                .Value = product.CategoryId;

            command.Parameters.Add("@IsActive", SqlDbType.Bit)
                .Value = product.IsActive;
        }
    }
}