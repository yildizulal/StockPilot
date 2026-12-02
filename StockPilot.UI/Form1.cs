using StockPilot.Business.Services;

namespace StockPilot.UI
{
    public partial class Form1 : Form
    {
        private readonly DatabaseService _databaseService;

        public Form1()
        {
            InitializeComponent();

            _databaseService = new DatabaseService();
        }

        private void btnTestConnection_Click_Click(object sender, EventArgs e)
        {
            try
            {
                bool isConnected =
                    _databaseService.CheckDatabaseConnection();

                if (isConnected)
                {
                    MessageBox.Show(
                        "SQL Server bağlantısı başarılı!",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "SQL Server bağlantısı kurulamadı.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "StockPilot - Hata Detayları",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}