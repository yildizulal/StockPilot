using Microsoft.Data.SqlClient;
using StockPilot.DataAccess.Database;
using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace StockPilot.DataAccess.Repositories
{
    public class CustomerRepository
    {
        public List<Customer> GetAll()
        {
            List<Customer> customers = new();

            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                SELECT
                    CustomerId,
                    FullName,
                    Email,
                    Phone,
                    Address,
                    IsActive,
                    CreatedAt
                FROM dbo.Customers
                ORDER BY CustomerId DESC;
                """;

            using SqlCommand command = new(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                customers.Add(MapCustomer(reader));
            }

            return customers;
        }

        public Customer? GetById(int customerId)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                SELECT
                    CustomerId,
                    FullName,
                    Email,
                    Phone,
                    Address,
                    IsActive,
                    CreatedAt
                FROM dbo.Customers
                WHERE CustomerId = @CustomerId;
                """;

            using SqlCommand command = new(query, connection);

            command.Parameters.Add(
                "@CustomerId", SqlDbType.Int).Value = customerId;

            using SqlDataReader reader = command.ExecuteReader();

            return reader.Read()
                ? MapCustomer(reader)
                : null;
        }

        public int Add(Customer customer)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                INSERT INTO dbo.Customers
                (
                    FullName,
                    Email,
                    Phone,
                    Address,
                    IsActive
                )
                OUTPUT INSERTED.CustomerId
                VALUES
                (
                    @FullName,
                    @Email,
                    @Phone,
                    @Address,
                    @IsActive
                );
                """;

            using SqlCommand command = new(query, connection);

            AddCustomerParameters(command, customer);

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public bool Update(Customer customer)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                UPDATE dbo.Customers
                SET
                    FullName = @FullName,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    IsActive = @IsActive
                WHERE CustomerId = @CustomerId;
                """;

            using SqlCommand command = new(query, connection);

            AddCustomerParameters(command, customer);

            command.Parameters.Add(
                "@CustomerId", SqlDbType.Int).Value =
                customer.CustomerId;

            return command.ExecuteNonQuery() > 0;
        }

        public bool SetActive(int customerId, bool isActive)
        {
            using SqlConnection connection =
                DbConnectionFactory.CreateConnection();

            connection.Open();

            const string query = """
                UPDATE dbo.Customers
                SET IsActive = @IsActive
                WHERE CustomerId = @CustomerId;
                """;

            using SqlCommand command = new(query, connection);

            command.Parameters.Add(
                "@CustomerId", SqlDbType.Int).Value = customerId;

            command.Parameters.Add(
                "@IsActive", SqlDbType.Bit).Value = isActive;

            return command.ExecuteNonQuery() > 0;
        }

        private static void AddCustomerParameters(
            SqlCommand command,
            Customer customer)
        {
            command.Parameters.Add(
                "@FullName", SqlDbType.NVarChar, 150).Value =
                customer.FullName;

            command.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 150).Value =
                (object?)customer.Email ?? DBNull.Value;

            command.Parameters.Add(
                "@Phone", SqlDbType.NVarChar, 30).Value =
                (object?)customer.Phone ?? DBNull.Value;

            command.Parameters.Add(
                "@Address", SqlDbType.NVarChar, 500).Value =
                (object?)customer.Address ?? DBNull.Value;

            command.Parameters.Add(
                "@IsActive", SqlDbType.Bit).Value =
                customer.IsActive;
        }

        private static Customer MapCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                CustomerId =
                    reader.GetInt32(
                        reader.GetOrdinal("CustomerId")),

                FullName =
                    reader.GetString(
                        reader.GetOrdinal("FullName")),

                Email =
                    GetNullableString(reader, "Email"),

                Phone =
                    GetNullableString(reader, "Phone"),

                Address =
                    GetNullableString(reader, "Address"),

                IsActive =
                    reader.GetBoolean(
                        reader.GetOrdinal("IsActive")),

                CreatedAt =
                    reader.GetDateTime(
                        reader.GetOrdinal("CreatedAt"))
            };
        }

        private static string? GetNullableString(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal = reader.GetOrdinal(columnName);

            return reader.IsDBNull(ordinal)
                ? null
                : reader.GetString(ordinal);
        }
    }
}