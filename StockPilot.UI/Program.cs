namespace StockPilot.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                new StockPilot.Business.Services.DatabaseService().CheckDatabaseConnection();
            }
            catch (Exception)
            {
                MessageBox.Show("Cannot connect to StockPilotDB. Check SQL Server and run database/StockPilotDB.sql if needed. See README for connection settings.", "StockPilot", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new MainForm());
        }
    }
}