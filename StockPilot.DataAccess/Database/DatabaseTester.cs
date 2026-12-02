using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace StockPilot.DataAccess.Database
{
    public static class DatabaseTester
    {
        public static bool TestConnection()
        {
            try
            {
                using SqlConnection connection =
                    DbConnectionFactory.CreateConnection();

                connection.Open();

                return connection.State == ConnectionState.Open;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "DATABASE ERROR: " + ex.ToString()
                );

                throw;
            }
        }
    }
}