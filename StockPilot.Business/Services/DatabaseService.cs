using System;
using System.Collections.Generic;
using System.Text;
using StockPilot.DataAccess.Database;


namespace StockPilot.Business.Services
{
    public class DatabaseService
    {
        public bool CheckDatabaseConnection()
        {
            return DatabaseTester.TestConnection();
        }
    }
}
