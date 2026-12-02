using Microsoft.Data.SqlClient;
using System;

namespace StockPilot.DataAccess.Database
{
    public static class DbConnectionFactory
    {
        private const string DefaultConnectionString =
            @"Server=localhost\SQLEXPRESS;
              Database=StockPilotDB;
              Trusted_Connection=True;
              TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            string connectionString =
                Environment.GetEnvironmentVariable(
                    "STOCKPILOT_CONNECTION_STRING")
                ?? DefaultConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}