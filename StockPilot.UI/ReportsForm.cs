using StockPilot.Business.Services;
using StockPilot.Entities.Models;
using StockPilot.UI.Controls;
using StockPilot.UI.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace StockPilot.UI
{
    public partial class ReportsForm : Form
    {
        private readonly ReportService _reportService = new();
        private readonly ExcelExportService _excelService = new();

        private readonly Color backgroundColor = AppTheme.Background;
        private readonly Color darkColor = AppTheme.Text;
        private readonly Color primaryColor = AppTheme.Primary;
        private readonly Color mutedColor = AppTheme.MutedText;
        private readonly Color greenColor = AppTheme.Success;
        private readonly Color redColor = AppTheme.Danger;

        private readonly ComboBox cmbReportType = new();
        private readonly DateTimePicker dtpStartDate = new();
        private readonly DateTimePicker dtpEndDate = new();
        private readonly DataGridView dgvReports = new();
        private readonly Label lblRecordCount = new();
        private readonly Label lblTotalStock = new();
        private readonly Label lblTotalValue = new();
        private readonly Label lblStatus = new();
        private readonly ModernButton btnGenerate = new();
        private readonly ModernButton btnExport = new();
        private readonly ModernButton btnExportExcel = new();
        private readonly TableLayoutPanel datePanel = new();

        private object? currentReportData;

        private const string InventoryReportName = "Inventory Report";
        private const string CriticalReportName = "Critical Stock Report";
        private const string CategoryReportName = "Category Report";
        private const string MovementReportName = "Stock Movement Report";

        public ReportsForm()
        {
            InitializeComponent();
            BuildInterface();
            GenerateReport();
        }

        private void BuildInterface()
        {
            SuspendLayout();
            Text = "Reports & Analytics";
            BackColor = backgroundColor;
            Controls.Clear();

            Panel viewport = new()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = backgroundColor
            };
            Controls.Add(viewport);

            // One minimum-width canvas keeps the table usable on narrow screens.
            // Width grows with the available viewport; height remains scrollable.
            Panel canvas = new()
            {
                Size = new Size(930, 940),
                BackColor = backgroundColor
            };
            viewport.Controls.Add(canvas);

            TableLayoutPanel layout = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(24, 22, 24, 30),
                BackColor = backgroundColor
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 265));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 400));
            canvas.Controls.Add(layout);

            layout.Controls.Add(BuildPageHeader(), 0, 0);
            layout.Controls.Add(BuildSummaryCards(), 0, 1);
            layout.Controls.Add(BuildFilters(), 0, 2);
            layout.Controls.Add(BuildReportTable(), 0, 3);

            void ResizeCanvas()
            {
                int width = Math.Max(930, viewport.ClientSize.Width);
                if (canvas.Width != width)
                    canvas.Width = width;
                layout.Width = width;
            }

            viewport.Resize += (_, _) => ResizeCanvas();
            ResizeCanvas();
            ResumeLayout(true);
        }

        private Control BuildPageHeader()
        {
            Panel panel = new() { Dock = DockStyle.Fill };
            panel.Controls.Add(new Label
            {
                Text = "Reporting Workspace",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = darkColor,
                Location = new Point(2, 0),
                AutoSize = true
            });
            panel.Controls.Add(new Label
            {
                Text = "Generate insights and export inventory data",
                Font = new Font("Segoe UI", 9),
                ForeColor = mutedColor,
                Location = new Point(4, 43),
                AutoSize = true
            });
            return panel;
        }

        private Control BuildSummaryCards()
        {
            TableLayoutPanel cards = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 16)
            };
            for (int i = 0; i < 3; i++)
                cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));

            cards.Controls.Add(CreateSummaryCard("TOTAL RECORDS", lblRecordCount, primaryColor), 0, 0);
            cards.Controls.Add(CreateSummaryCard("TOTAL STOCK / MOVEMENT", lblTotalStock, greenColor), 1, 0);
            cards.Controls.Add(CreateSummaryCard("TOTAL VALUE", lblTotalValue, AppTheme.Warning), 2, 0);
            return cards;
        }

        private Control CreateSummaryCard(string title, Label value, Color accent)
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(18),
                BackColor = AppTheme.Surface,
                CornerRadius = 12
            };
            Panel stripe = new()
            {
                BackColor = accent,
                Width = 4,
                Dock = DockStyle.Left
            };
            Label titleLabel = new()
            {
                Text = title,
                ForeColor = mutedColor,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Location = new Point(22, 17),
                AutoSize = true
            };
            value.Text = "—";
            value.ForeColor = darkColor;
            value.Font = new Font("Segoe UI", 19, FontStyle.Bold);
            value.Location = new Point(22, 52);
            value.AutoSize = true;
            card.Controls.Add(stripe);
            card.Controls.Add(titleLabel);
            card.Controls.Add(value);
            return card;
        }

        private const string SalesReportName = "Sales Report";

        private Control BuildFilters()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                CornerRadius = 14,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(22, 14, 22, 12)
            };

            TableLayoutPanel outer = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4
            };
            outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            card.Controls.Add(outer);

            outer.Controls.Add(new Label
            {
                Text = "Report Configuration",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            TableLayoutPanel inputs = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            outer.Controls.Add(inputs, 0, 1);

            TableLayoutPanel typeGroup = MakeFieldGroup("Report Type");
            cmbReportType.Dock = DockStyle.Fill;
            cmbReportType.Margin = new Padding(0, 5, 12, 4);
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Font = new Font("Segoe UI", 10);
            cmbReportType.Items.AddRange(new object[]
                {
                    InventoryReportName,
                    CriticalReportName,
                    CategoryReportName,
                    MovementReportName,
                    SalesReportName
                });
            typeGroup.Controls.Add(cmbReportType, 0, 1);
            inputs.Controls.Add(typeGroup, 0, 0);

            datePanel.Dock = DockStyle.Fill;
            datePanel.ColumnCount = 2;
            datePanel.RowCount = 1;
            datePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            datePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            inputs.Controls.Add(datePanel, 1, 0);

            TableLayoutPanel startGroup = MakeFieldGroup("Start Date");
            TableLayoutPanel endGroup = MakeFieldGroup("End Date");
            ConfigureDatePicker(dtpStartDate);
            ConfigureDatePicker(dtpEndDate);
            dtpStartDate.Value = DateTime.Today.AddDays(-30);
            dtpEndDate.Value = DateTime.Today;
            startGroup.Controls.Add(dtpStartDate, 0, 1);
            endGroup.Controls.Add(dtpEndDate, 0, 1);
            datePanel.Controls.Add(startGroup, 0, 0);
            datePanel.Controls.Add(endGroup, 1, 0);

            FlowLayoutPanel actions = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 0)
            };
            ConfigureAction(btnGenerate, "Generate Report", primaryColor, 180);
            ConfigureAction(btnExport, "Export CSV", greenColor, 145);
            ConfigureAction(btnExportExcel, "Export Excel", ColorTranslator.FromHtml("#059669"), 145);
            actions.Controls.AddRange(new Control[] { btnGenerate, btnExport, btnExportExcel });
            outer.Controls.Add(actions, 0, 2);

            lblStatus.Text = "Select a report to begin.";
            lblStatus.ForeColor = mutedColor;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI", 9);
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            outer.Controls.Add(lblStatus, 0, 3);

            btnGenerate.Click += (_, _) => GenerateReport();
            btnExport.Click += (_, _) => ExportCsv();
            btnExportExcel.Click += (_, _) => ExportExcel();
            cmbReportType.SelectedIndexChanged += (_, _) =>
            {
                UpdateDateVisibility();
                InvalidateReport("Report type changed. Generate a new report.");
            };
            dtpStartDate.ValueChanged += (_, _) => InvalidateMovementReport();
            dtpEndDate.ValueChanged += (_, _) => InvalidateMovementReport();
            cmbReportType.SelectedIndex = 0;
            return card;
        }

        private static TableLayoutPanel MakeFieldGroup(string caption)
        {
            TableLayoutPanel group = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 8, 0)
            };
            group.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            group.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            group.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            group.Controls.Add(new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                ForeColor = AppTheme.Text,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            }, 0, 0);
            return group;
        }

        private static void ConfigureDatePicker(DateTimePicker picker)
        {
            picker.Dock = DockStyle.Fill;
            picker.Margin = new Padding(0, 5, 10, 4);
            picker.Format = DateTimePickerFormat.Short;
            picker.Font = new Font("Segoe UI", 10);
        }

        private static void ConfigureAction(ModernButton button, string text, Color color, int width)
        {
            button.Text = text;
            button.BaseColor = color;
            button.HoverColor = ControlPaint.Dark(color);
            button.BorderRadius = 9;
            button.Size = new Size(width, 42);
            button.Margin = new Padding(0, 0, 12, 0);
        }

        private Control BuildReportTable()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                BackColor = AppTheme.Surface,
                CornerRadius = 14,
                Padding = new Padding(20, 14, 20, 20),
                Margin = new Padding(0)
            };
            TableLayoutPanel inner = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            inner.Controls.Add(new Label
            {
                Text = "Report Results",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = darkColor,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            dgvReports.Dock = DockStyle.Fill;
            dgvReports.BackgroundColor = Color.White;
            dgvReports.BorderStyle = BorderStyle.None;
            dgvReports.ReadOnly = true;
            dgvReports.AllowUserToAddRows = false;
            dgvReports.AllowUserToDeleteRows = false;
            dgvReports.AllowUserToResizeRows = false;
            dgvReports.RowHeadersVisible = false;
            dgvReports.MultiSelect = false;
            dgvReports.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReports.EnableHeadersVisualStyles = false;
            dgvReports.ColumnHeadersHeight = 42;
            dgvReports.RowTemplate.Height = 34;
            dgvReports.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Sidebar;
            dgvReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReports.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReports.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dgvReports.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            dgvReports.DefaultCellStyle.SelectionForeColor = darkColor;
            dgvReports.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
            dgvReports.GridColor = AppTheme.Border;
            inner.Controls.Add(dgvReports, 0, 1);
            card.Controls.Add(inner);
            return card;
        }

        private void UpdateDateVisibility()
        {
            string reportType =
                cmbReportType.SelectedItem?.ToString()
                ?? string.Empty;

            datePanel.Visible =
                reportType == MovementReportName ||
                reportType == SalesReportName;
        }

        private void ResetSummary()
        {
            lblRecordCount.Text = "—";
            lblTotalStock.Text = "—";
            lblTotalValue.Text = "—";
        }

        private void InvalidateReport(string message)
        {
            currentReportData = null;
            dgvReports.DataSource = null;
            ResetSummary();
            btnExport.Enabled = false;
            btnExportExcel.Enabled = false;
            lblStatus.Text = message;
            lblStatus.ForeColor = mutedColor;
        }

        private void InvalidateMovementReport()
        {
            string reportType =
                cmbReportType.SelectedItem?.ToString()
                ?? string.Empty;

            if (reportType == MovementReportName ||
                reportType == SalesReportName)
            {
                InvalidateReport(
                    "Date range changed. Generate a new report.");
            }
        }

        // =========================================
        // EXCEL EXPORT
        // =========================================

        private void ExportExcel()
        {
            if (currentReportData == null ||
                dgvReports.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please generate a report first.",
                    "Excel Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using SaveFileDialog dialog = new()
            {
                Title = "Export Report to Excel",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName =
                    $"StockPilot_Report_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                string reportType =
                    cmbReportType.SelectedItem?.ToString()
                    ?? string.Empty;

                switch (reportType)
                {
                    case InventoryReportName:

                        if (currentReportData is List<InventoryReport> inventory)
                        {
                            _excelService.ExportInventory(
                                inventory,
                                dialog.FileName);
                        }

                        break;

                    case CriticalReportName:

                        if (currentReportData is List<InventoryReport> critical)
                        {
                            _excelService.ExportInventory(
                                critical,
                                dialog.FileName,
                                criticalOnly: true);
                        }

                        break;

                    case CategoryReportName:

                        if (currentReportData is List<CategoryReport> categories)
                        {
                            _excelService.ExportCategories(
                                categories,
                                dialog.FileName);
                        }

                        break;

                    case MovementReportName:

                        if (currentReportData is List<StockMovementReport> movements)
                        {
                            _excelService.ExportMovements(
                                movements,
                                dialog.FileName);
                        }

                        break;

                    case SalesReportName:

                        if (currentReportData is List<SalesReport> sales)
                        {
                            _excelService.ExportSales(
                                sales,
                                dialog.FileName);
                        }

                        break;
                }

                MessageBox.Show(
                    "Excel report exported successfully!",
                    "Export Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Excel Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // GENERATE REPORT
        // =========================================

        private void GenerateReport()
        {
            try
            {
                string reportType =
                    cmbReportType.SelectedItem?.ToString()
                    ?? InventoryReportName;

                dgvReports.DataSource = null;
                ResetSummary();

                currentReportData = null;
                btnExport.Enabled = false;
                btnExportExcel.Enabled = false;

                if (reportType == MovementReportName &&
                    dtpStartDate.Value.Date > dtpEndDate.Value.Date)
                {
                    throw new InvalidOperationException(
                        "Start date cannot be after end date.");
                }

                switch (reportType)
                {
                    case InventoryReportName:

                        List<InventoryReport> inventory =
                            _reportService.GetInventoryReport();

                        dgvReports.DataSource = inventory;

                        currentReportData = inventory;

                        UpdateInventorySummary(inventory);

                        break;

                    case CriticalReportName:

                        List<InventoryReport> critical =
                            _reportService.GetCriticalStockReport();

                        dgvReports.DataSource = critical;

                        currentReportData = critical;

                        UpdateInventorySummary(critical);

                        break;

                    case CategoryReportName:

                        List<CategoryReport> categories =
                            _reportService.GetCategoryReport();

                        dgvReports.DataSource = categories;

                        currentReportData = categories;

                        UpdateCategorySummary(categories);

                        break;

                    case SalesReportName:

                        List<SalesReport> sales =
                            _reportService.GetSalesReport(
                                dtpStartDate.Value.Date,
                                dtpEndDate.Value.Date);

                        dgvReports.DataSource = sales.Select(s => new
                        {
                            s.SaleId,
                            s.CustomerName,

                            SaleDate = DateTime.SpecifyKind(
                                s.SaleDate,
                                DateTimeKind.Utc
                            ).ToLocalTime(),

                            s.TotalAmount,
                            s.Status

                        }).ToList();

                        currentReportData = sales;

                        UpdateSalesSummary(sales);

                        break;

                    case MovementReportName:

                        List<StockMovementReport> movements =
                            _reportService.GetStockMovementReport(
                                dtpStartDate.Value.Date,
                                dtpEndDate.Value.Date);

                        if ((reportType == MovementReportName ||
                             reportType == SalesReportName) &&
                            dtpStartDate.Value.Date > dtpEndDate.Value.Date)
                                                {
                            throw new InvalidOperationException(
                                "Start date cannot be after end date.");
                        }

                        dgvReports.DataSource = movements.Select(m => new
                        {
                            m.MovementId,
                            m.ProductName,
                            m.CategoryName,
                            m.MovementType,
                            m.Quantity,
                            m.Description,

                            CreatedAt = DateTime.SpecifyKind(
                                m.CreatedAt,
                                DateTimeKind.Utc
                            ).ToLocalTime()

                        }).ToList();

                        currentReportData = movements;

                        UpdateMovementSummary(movements);

                        break;
                }

                FormatReportColumns();

                dgvReports.ClearSelection();

                lblStatus.Text = "Report generated successfully.";
                lblStatus.ForeColor = greenColor;

                btnExport.Enabled = dgvReports.Rows.Count > 0;
                btnExportExcel.Enabled =
                dgvReports.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                currentReportData = null;
                dgvReports.DataSource = null;
                ResetSummary();
                btnExport.Enabled = false;
                btnExportExcel.Enabled = false;
                lblStatus.Text = "Report generation failed.";
                lblStatus.ForeColor = redColor;

                MessageBox.Show(
                    ex.Message,
                    "Report Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // SUMMARY: INVENTORY
        // =========================================

        private void UpdateInventorySummary(
            List<InventoryReport> reports)
        {
            lblRecordCount.Text =
                reports.Count.ToString("N0");

            lblTotalStock.Text =
                reports.Sum(r => (long)r.StockQuantity)
                    .ToString("N0");

            lblTotalValue.Text =
                reports.Sum(r => r.StockValue)
                    .ToString("N2") + " TL";
        }

        // =========================================
        // SUMMARY: CATEGORY
        // =========================================

        private void UpdateCategorySummary(
            List<CategoryReport> reports)
        {
            lblRecordCount.Text =
                reports.Count.ToString("N0");

            lblTotalStock.Text =
                reports.Sum(r => (long)r.TotalStockQuantity)
                    .ToString("N0");

            lblTotalValue.Text =
                reports.Sum(r => r.TotalStockValue)
                    .ToString("N2") + " TL";
        }

        // =========================================
        // SUMMARY: MOVEMENTS
        // =========================================

        private void UpdateMovementSummary(
            List<StockMovementReport> reports)
        {
            lblRecordCount.Text =
                reports.Count.ToString("N0");

            long incoming = reports
                .Where(r => r.MovementType == "IN")
                .Sum(r => (long)r.Quantity);

            long outgoing = reports
                .Where(r => r.MovementType == "OUT")
                .Sum(r => (long)r.Quantity);

            lblTotalStock.Text =
                $"+{incoming:N0} / -{outgoing:N0}";

            lblTotalValue.Text = "—";
        }

        // =========================================
        // FORMAT COLUMNS
        // =========================================

        private void FormatReportColumns()
        {
            string reportType =
                cmbReportType.SelectedItem?.ToString()
                ?? string.Empty;

            if (reportType == InventoryReportName ||
                reportType == CriticalReportName)
            {
                FormatMoneyColumn("PurchasePrice");
                FormatMoneyColumn("SalePrice");
                FormatMoneyColumn("StockValue");
                FormatMoneyColumn("PotentialRevenue");

                if (dgvReports.Columns["StockStatus"] is
                    DataGridViewColumn statusColumn)
                {
                    statusColumn.HeaderText = "Stock Status";
                }
            }

            if (reportType == CategoryReportName)
            {
                FormatMoneyColumn("TotalStockValue");
                FormatMoneyColumn("PotentialRevenue");
            }

            if (reportType == MovementReportName)
            {
                if (dgvReports.Columns["CreatedAt"] is
                    DataGridViewColumn dateColumn)
                {
                    dateColumn.DefaultCellStyle.Format =
                        "dd.MM.yyyy HH:mm";
                }
            }

            if (reportType == SalesReportName)
            {
                FormatMoneyColumn("TotalAmount");

                if (dgvReports.Columns["SaleDate"] is
                    DataGridViewColumn dateColumn)
                {
                    dateColumn.DefaultCellStyle.Format =
                        "dd.MM.yyyy HH:mm";
                }
            }
        }

        private void FormatMoneyColumn(string columnName)
        {
            if (dgvReports.Columns[columnName] is
                DataGridViewColumn column)
            {
                column.DefaultCellStyle.Format = "N2";

                column.DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        // =========================================
        // CSV EXPORT
        // =========================================

        private void ExportCsv()
        {
            if (currentReportData == null ||
                dgvReports.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Please generate a report first.",
                    "Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            using SaveFileDialog dialog = new()
            {
                Title = "Export Report as CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName =
                    $"StockPilot_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                StringBuilder csv = new();

                // COLUMN HEADERS

                var columns = dgvReports.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .OrderBy(c => c.DisplayIndex)
                    .ToList();

                csv.AppendLine(string.Join(
                    ",",
                    columns.Select(c =>
                        EscapeCsv(c.HeaderText))));

                // DATA ROWS

                foreach (DataGridViewRow row in dgvReports.Rows)
                {
                    if (row.IsNewRow)
                    {
                        continue;
                    }

                    List<string> values = new();

                    foreach (DataGridViewColumn column in columns)
                    {
                        object? value =
                            row.Cells[column.Index].Value;

                        string text = value switch
                        {
                            null => string.Empty,

                            DateTime date =>
                                date.ToString(
                                    "yyyy-MM-dd HH:mm:ss",
                                    CultureInfo.InvariantCulture),

                            IFormattable formattable =>
                                formattable.ToString(
                                    null,
                                    CultureInfo.InvariantCulture)
                                ?? string.Empty,

                            _ => value.ToString()
                                ?? string.Empty
                        };

                        values.Add(EscapeCsv(text));
                    }

                    csv.AppendLine(string.Join(",", values));
                }

                File.WriteAllText(
                    dialog.FileName,
                    csv.ToString(),
                    new UTF8Encoding(true));

                MessageBox.Show(
                    "Report exported successfully!",
                    "Export Completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string value)
        {
            // Prevent spreadsheet applications from
            // interpreting untrusted text as formulas.

            if (!string.IsNullOrEmpty(value))
            {
                string trimmed = value.TrimStart();

                if (trimmed.Length > 0 &&
                    "=+-@\t\r\n".Contains(trimmed[0]))
                {
                    value = "'" + value;
                }
            }

            return "\"" +
                value.Replace("\"", "\"\"") +
                "\"";
        }

        private void UpdateSalesSummary(List<SalesReport> reports)
        {
            var completedSales = reports
                .Where(s => s.Status == "Completed")
                .ToList();

            lblRecordCount.Text =
                reports.Count.ToString("N0");

            lblTotalStock.Text =
                completedSales.Count.ToString("N0");

            lblTotalValue.Text =
                completedSales.Sum(s => s.TotalAmount)
                    .ToString("N2") + " TL";
        }
    }
}
