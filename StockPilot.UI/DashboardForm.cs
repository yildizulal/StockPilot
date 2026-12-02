using StockPilot.Business.Services;
using StockPilot.Entities.Models;
using StockPilot.UI.Controls;
using StockPilot.UI.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StockPilot.UI
{
    public partial class DashboardForm : Form
    {
        private readonly DashboardService _dashboardService = new();
        private readonly Dictionary<string, Label> _values = new();
        private readonly TableLayoutPanel _statsGrid = new();
        private readonly TableLayoutPanel _categoryChart = new();
        private readonly DataGridView _criticalGrid = new();
        private readonly Label _lastUpdated = new();
        private readonly Label _criticalCount = new();
        private readonly Color _purple = ColorTranslator.FromHtml("#7C3AED");
        private readonly Color _cyan = ColorTranslator.FromHtml("#0891B2");
        private readonly Color _orange = ColorTranslator.FromHtml("#D97706");
        private readonly Color _softRed = ColorTranslator.FromHtml("#FEF2F2");

        public DashboardForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadDashboard();
        }

        private void BuildInterface()
        {
            Text = "Dashboard";
            BackColor = AppTheme.Background;
            Controls.Clear();

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = AppTheme.Background };
            Controls.Add(scroll);

            var page = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(24),
                BackColor = AppTheme.Background
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            scroll.Controls.Add(page);

            BuildHeader(page);
            BuildStatistics(page);
            BuildCategorySection(page);
            BuildCriticalSection(page);

            void ResizePage() => page.Width = Math.Max(780, scroll.ClientSize.Width);
            scroll.Resize += (_, _) => ResizePage();
            ResizePage();
        }

        private void BuildHeader(TableLayoutPanel page)
        {
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Height = 94,
                ColumnCount = 2,
                Margin = new Padding(0, 0, 0, 14)
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));

            var info = new Panel { Dock = DockStyle.Fill };
            info.Controls.Add(new Label
            {
                Text = "Inventory Overview",
                Font = AppTheme.PageTitle,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Location = new Point(0, 0)
            });
            info.Controls.Add(new Label
            {
                Text = "Live inventory metrics, category breakdown and stock alerts",
                Font = AppTheme.Body,
                ForeColor = AppTheme.MutedText,
                AutoSize = true,
                Location = new Point(2, 43)
            });
            _lastUpdated.Text = "Last updated: —";
            _lastUpdated.Font = AppTheme.Small;
            _lastUpdated.ForeColor = AppTheme.MutedText;
            _lastUpdated.AutoSize = true;
            _lastUpdated.Location = new Point(2, 69);
            info.Controls.Add(_lastUpdated);

            var refresh = new ModernButton
            {
                Text = "↻  Refresh Dashboard",
                BaseColor = AppTheme.Primary,
                HoverColor = AppTheme.PrimaryHover,
                BorderRadius = 10,
                Size = new Size(178, 42),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Margin = new Padding(0, 10, 0, 0)
            };
            refresh.Click += (_, _) => LoadDashboard();
            row.Controls.Add(info, 0, 0);
            row.Controls.Add(refresh, 1, 0);
            page.Controls.Add(row);
        }

        private void BuildStatistics(TableLayoutPanel page)
        {
            _statsGrid.Dock = DockStyle.Fill;

            // 3 satır için daha fazla yükseklik
            _statsGrid.Height = 420;

            _statsGrid.ColumnCount = 3;
            _statsGrid.RowCount = 3;

            _statsGrid.Margin = new Padding(0, 0, 0, 20);

            _statsGrid.ColumnStyles.Clear();
            _statsGrid.RowStyles.Clear();

            for (int i = 0; i < 3; i++)
            {
                _statsGrid.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / 3f));
            }

            for (int i = 0; i < 3; i++)
            {
                _statsGrid.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / 3f));
            }

            // ROW 1 — PRODUCTS
            AddStat("TOTAL PRODUCTS", "total", 0, 0, AppTheme.Primary);

            AddStat("ACTIVE PRODUCTS", "active", 1, 0, AppTheme.Success);

            AddStat("ACTIVE CATEGORIES", "categories", 2, 0, _purple);

            // ROW 2 — INVENTORY
            AddStat("CRITICAL STOCK", "critical", 0, 1, AppTheme.Danger);

            AddStat("TOTAL STOCK VALUE", "stockValue", 1, 1, _cyan);

            AddStat("POTENTIAL REVENUE", "revenue", 2, 1, _orange);

            // ROW 3 — SALES
            AddStat("TOTAL SALES", "totalSales", 0, 2, AppTheme.Primary);

            AddStat("SALES REVENUE", "salesRevenue", 1, 2, AppTheme.Success);

            AddStat("TODAY'S SALES (UTC)", "todaySales", 2, 2, _purple);

            page.Controls.Add(_statsGrid);
        }

        private void AddStat(string title, string key, int column, int row, Color accent)
        {
            var card = new ModernCard
            {
                Dock = DockStyle.Fill,
                CornerRadius = 13,
                Margin = new Padding(0, 0, 14, 14),
                Padding = new Padding(18),
                BackColor = AppTheme.Surface
            };
            var accentLine = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = accent
            };
            var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 8, 4, 0) };
            var caption = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 26,
                Font = AppTheme.Small,
                ForeColor = AppTheme.MutedText
            };
            var value = new Label
            {
                Text = "—",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            content.Controls.Add(value);
            content.Controls.Add(caption);
            card.Controls.Add(content);
            card.Controls.Add(accentLine);
            _statsGrid.Controls.Add(card, column, row);
            _values[key] = value;
        }

        private void BuildCategorySection(TableLayoutPanel page)
        {
            var card = new ModernCard
            {
                Dock = DockStyle.Fill,
                Height = 332,
                CornerRadius = 14,
                Margin = new Padding(0, 0, 0, 20),
                Padding = new Padding(22)
            };
            var title = new Label
            {
                Text = "Category Distribution",
                Dock = DockStyle.Top,
                Height = 44,
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text
            };
            _categoryChart.Dock = DockStyle.Fill;
            _categoryChart.ColumnCount = 1;
            _categoryChart.AutoScroll = true;
            _categoryChart.Padding = new Padding(0, 6, 0, 0);
            _categoryChart.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.Controls.Add(_categoryChart);
            card.Controls.Add(title);
            page.Controls.Add(card);
        }

        private void BuildCriticalSection(TableLayoutPanel page)
        {
            var card = new ModernCard
            {
                Dock = DockStyle.Fill,
                Height = 365,
                CornerRadius = 14,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(22)
            };
            var heading = new Panel { Dock = DockStyle.Top, Height = 45 };
            heading.Controls.Add(new Label
            {
                Text = "Critical Stock Alerts",
                Dock = DockStyle.Left,
                Width = 250,
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text
            });
            _criticalCount.Dock = DockStyle.Right;
            _criticalCount.Width = 170;
            _criticalCount.TextAlign = ContentAlignment.TopRight;
            _criticalCount.ForeColor = AppTheme.Danger;
            _criticalCount.Font = AppTheme.BodyBold;
            heading.Controls.Add(_criticalCount);

            _criticalGrid.Dock = DockStyle.Fill;
            _criticalGrid.BackgroundColor = Color.White;
            _criticalGrid.BorderStyle = BorderStyle.None;
            _criticalGrid.ReadOnly = true;
            _criticalGrid.AllowUserToAddRows = false;
            _criticalGrid.AllowUserToDeleteRows = false;
            _criticalGrid.RowHeadersVisible = false;
            _criticalGrid.MultiSelect = false;
            _criticalGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _criticalGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _criticalGrid.EnableHeadersVisualStyles = false;
            _criticalGrid.ColumnHeadersHeight = 44;
            _criticalGrid.RowTemplate.Height = 38;
            _criticalGrid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Sidebar;
            _criticalGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _criticalGrid.ColumnHeadersDefaultCellStyle.Font = AppTheme.BodyBold;
            _criticalGrid.DefaultCellStyle.Font = AppTheme.Body;
            _criticalGrid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            _criticalGrid.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            _criticalGrid.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.Background;

            card.Controls.Add(_criticalGrid);
            card.Controls.Add(heading);
            page.Controls.Add(card);
        }

        private void LoadDashboard()
        {
            try
            {
                DashboardStats stats = _dashboardService.GetDashboardStats();
                List<CategoryDistribution> categories = _dashboardService.GetCategoryDistribution();
                List<Product> critical = _dashboardService.GetCriticalStockProducts();
                UpdateStatistics(stats);
                UpdateCategoryChart(categories);
                UpdateCriticalTable(critical);
                _lastUpdated.Text = $"Last updated: {DateTime.Now:dd.MM.yyyy HH:mm}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dashboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStatistics(DashboardStats stats)
        {
            // PRODUCT STATISTICS

            _values["total"].Text =
                stats.TotalProducts.ToString("N0");

            _values["active"].Text =
                stats.ActiveProducts.ToString("N0");

            _values["categories"].Text =
                stats.ActiveCategories.ToString("N0");

            // INVENTORY STATISTICS

            _values["critical"].Text =
                stats.CriticalStockProducts.ToString("N0");

            _values["stockValue"].Text =
                $"{stats.TotalStockValue:N2} ₺";

            _values["revenue"].Text =
                $"{stats.PotentialRevenue:N2} ₺";

            // SALES STATISTICS

            _values["totalSales"].Text =
                stats.TotalSales.ToString("N0");

            _values["salesRevenue"].Text =
                $"{stats.TotalSalesRevenue:N2} ₺";

            _values["todaySales"].Text =
                stats.TodaySales.ToString("N0");

            // CRITICAL STOCK COLOR

            _values["critical"].ForeColor =
                stats.CriticalStockProducts > 0
                    ? AppTheme.Danger
                    : AppTheme.Success;
        }

        private void UpdateCategoryChart(List<CategoryDistribution> categories)
        {
            _categoryChart.SuspendLayout();
            try
            {
                _categoryChart.Controls.Clear();
                _categoryChart.RowStyles.Clear();
                _categoryChart.RowCount = 0;

                if (categories.Count == 0)
                {
                    _categoryChart.RowCount = 1;
                    _categoryChart.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
                    _categoryChart.Controls.Add(new Label
                    {
                        Text = "No category data available.",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ForeColor = AppTheme.MutedText
                    }, 0, 0);
                    return;
                }

                int maxCount = Math.Max(1, categories.Max(c => c.ProductCount));
                foreach (CategoryDistribution category in categories)
                {
                    int index = _categoryChart.RowCount++;
                    _categoryChart.RowStyles.Add(new RowStyle(SizeType.Absolute, 49));
                    var row = new TableLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        ColumnCount = 3,
                        RowCount = 1,
                        Margin = new Padding(0, 4, 0, 4)
                    };
                    row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
                    row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    row.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
                    row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                    row.Controls.Add(new Label
                    {
                        Text = category.CategoryName,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Font = AppTheme.Body,
                        ForeColor = AppTheme.Text,
                        AutoEllipsis = true
                    }, 0, 0);
                    var trackHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5, 14, 5, 14) };
                    var track = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.Border };
                    var fill = new Panel { Dock = DockStyle.Left, BackColor = AppTheme.Primary };
                    track.Controls.Add(fill);
                    trackHost.Controls.Add(track);
                    track.Resize += (_, _) =>
                    {
                        fill.Width = (int)Math.Round(track.ClientSize.Width *
                            (double)category.ProductCount / maxCount);
                    };
                    row.Controls.Add(trackHost, 1, 0);
                    row.Controls.Add(new Label
                    {
                        Text = $"{category.ProductCount} products",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleRight,
                        ForeColor = AppTheme.MutedText,
                        Font = AppTheme.Small
                    }, 2, 0);
                    _categoryChart.Controls.Add(row, 0, index);
                }
            }
            finally
            {
                _categoryChart.ResumeLayout(true);
            }
        }

        private void UpdateCriticalTable(List<Product> products)
        {
            var rows = products.Select(p => new
            {
                Product = p.Name,
                Barcode = p.Barcode,
                Category = p.CategoryName,
                CurrentStock = p.StockQuantity,
                MinimumStock = p.MinimumStockLevel,
                Status = p.StockQuantity == 0 ? "Out of Stock" : "Low Stock"
            }).ToList();

            _criticalGrid.DataSource = null;
            _criticalGrid.DataSource = rows;
            if (_criticalGrid.Columns["CurrentStock"] is DataGridViewColumn stock)
                stock.HeaderText = "Current Stock";
            if (_criticalGrid.Columns["MinimumStock"] is DataGridViewColumn min)
                min.HeaderText = "Minimum Stock";
            _criticalGrid.ClearSelection();
            _criticalCount.Text = $"{rows.Count} alert(s)";
            foreach (DataGridViewRow row in _criticalGrid.Rows)
            {
                row.DefaultCellStyle.BackColor = _softRed;
                row.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#991B1B");
            }
        }
    }
}
