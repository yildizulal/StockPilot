using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;

namespace StockPilot.DataAccess.Repositories
{
    public class CategoryRepository
    {
        // 1. TÜM KATEGORİLERİ GETİR
        public List<Category> GetAll()
        {
            List<Category> categories = new List<Category>();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT Id, Name, Description, IsActive, CreatedAt
                FROM Categories
                ORDER BY Id DESC";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader =
                command.ExecuteReader();

            while (reader.Read())
            {
                Category category = new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2)
                        ? string.Empty
                        : reader.GetString(2),
                    IsActive = reader.GetBoolean(3),
                    CreatedAt = reader.GetDateTime(4)
                };

                categories.Add(category);
            }

            return categories;
        }

        // 2. ID'YE GÖRE KATEGORİ GETİR
        public Category? GetById(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                SELECT Id, Name, Description, IsActive, CreatedAt
                FROM Categories
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            using SqlDataReader reader =
                command.ExecuteReader();

            if (reader.Read())
            {
                return new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Description = reader.IsDBNull(2)
                        ? string.Empty
                        : reader.GetString(2),
                    IsActive = reader.GetBoolean(3),
                    CreatedAt = reader.GetDateTime(4)
                };
            }

            return null;
        }

        // 3. YENİ KATEGORİ EKLE
        public int Add(Category category)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                INSERT INTO Categories
                    (Name, Description, IsActive)
                OUTPUT INSERTED.Id
                VALUES
                    (@Name, @Description, @IsActive)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Name", category.Name);

            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(category.Description)
                    ? DBNull.Value
                    : category.Description);

            command.Parameters.AddWithValue(
                "@IsActive", category.IsActive);

            return (int)command.ExecuteScalar()!;
        }

        // 4. KATEGORİ GÜNCELLE
        public bool Update(Category category)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                UPDATE Categories
                SET Name = @Name,
                    Description = @Description,
                    IsActive = @IsActive
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", category.Id);
            command.Parameters.AddWithValue("@Name", category.Name);
            command.Parameters.AddWithValue(
                "@Description",
                string.IsNullOrWhiteSpace(category.Description)
                    ? DBNull.Value
                    : category.Description);
            command.Parameters.AddWithValue(
                "@IsActive", category.IsActive);

            return command.ExecuteNonQuery() > 0;
        }

        // 5. KATEGORİYİ PASİFE AL
        public bool Deactivate(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
                UPDATE Categories
                SET IsActive = 0
                WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }

        public bool ExistsByName(string name, int? excludeId = null)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            string query = @"
        SELECT COUNT(1)
        FROM Categories
        WHERE Name = @Name
        AND (@ExcludeId IS NULL OR Id <> @ExcludeId)";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", name);

            command.Parameters.AddWithValue(
                "@ExcludeId",
                excludeId.HasValue
                    ? excludeId.Value
                    : DBNull.Value);

            return (int)command.ExecuteScalar()! > 0;
        }

        public bool Activate(int id)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = @"
        UPDATE Categories
        SET IsActive = 1
        WHERE Id = @Id";

            using SqlCommand command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}