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
    public partial class SalesForm : Form
    {
        private readonly SaleService _saleService = new();
        private readonly CustomerService _customerService = new();
        private readonly ProductService _productService = new();
        private readonly ModernButton btnCancelSale = new();
        private readonly ModernButton btnViewReceipt = new();
        private readonly ComboBox cmbCustomer = new();
        private readonly ComboBox cmbProduct = new();
        private readonly NumericUpDown numQuantity = new();
        private readonly DataGridView dgvCart = new();
        private readonly DataGridView dgvSales = new();
        private readonly DataGridView dgvDetails = new();
        private readonly Label lblTotal = new();
        private readonly Label lblStock = new();
        private readonly Label lblTotalSales = new();
        private readonly Label lblRevenue = new();
        private readonly Label lblToday = new();
        private readonly List<SaleItem> cart = new();
        private readonly BindingSource cartSource = new();

        private readonly ComboBox cmbFilterCustomer = new();

        private readonly DateTimePicker dtpFilterStart = new();
        private readonly DateTimePicker dtpFilterEnd = new();

        private readonly ModernButton btnApplyFilters = new();
        private readonly ModernButton btnClearFilters = new();


        private readonly ComboBox cmbFilterStatus = new();

        private readonly Label lblFilteredCount = new();
        private readonly Label lblFilteredRevenue = new();

        private bool filtersApplied = false;

        private List<Sale> allSales = new();

        private readonly Color primary = ColorTranslator.FromHtml("#2563EB");
        private readonly Color text = ColorTranslator.FromHtml("#0F172A");
        private readonly Color muted = ColorTranslator.FromHtml("#64748B");
        private readonly Color background = ColorTranslator.FromHtml("#F8FAFC");

        public SalesForm()
        {
            InitializeComponent();

            BuildInterface();

            LoadCustomersAndProducts();

            LoadCustomerFilter();

            LoadSales();
        }

        private void BuildInterface()
        {
            Controls.Clear();
            Text = "Sales Management";
            BackColor = background;

            Panel scroll = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = background };
            Controls.Add(scroll);

            TableLayoutPanel page = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(24, 20, 24, 24)
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            scroll.Controls.Add(page);
            scroll.Resize += (_, _) => page.Width = Math.Max(850, scroll.ClientSize.Width);
            page.Width = Math.Max(850, scroll.ClientSize.Width);

            Label heading = new()
            {
                Text = "Sales Management",
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = text,
                Dock = DockStyle.Fill,
                Height = 55,
                Margin = new Padding(0, 0, 0, 4)
            };
            page.Controls.Add(heading);

            Label subheading = new()
            {
                Text = "Create sales, manage the cart and review transactions",
                Font = new Font("Segoe UI", 10),
                ForeColor = muted,
                Dock = DockStyle.Fill,
                Height = 35,
                Margin = new Padding(0, 0, 0, 14)
            };
            page.Controls.Add(subheading);

            TableLayoutPanel stats = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Height = 112,
                Margin = new Padding(0, 0, 0, 18)
            };
            for (int i = 0; i < 3; i++)
                stats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            stats.Controls.Add(StatCard("TOTAL SALES", lblTotalSales), 0, 0);
            stats.Controls.Add(StatCard("TOTAL REVENUE", lblRevenue), 1, 0);
            stats.Controls.Add(StatCard("TODAY'S SALES (UTC)", lblToday), 2, 0);
            page.Controls.Add(stats);

            ModernCard saleCard = Card(455);
            page.Controls.Add(saleCard);
            AddTitle(saleCard, "New Sale", 22, 16);

            TableLayoutPanel selectors = new()
            {
                Location = new Point(22, 65),
                Size = new Size(740, 78),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ColumnCount = 3,
                RowCount = 1
            };
            selectors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            selectors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            selectors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            selectors.Controls.Add(Field("Customer", cmbCustomer), 0, 0);
            selectors.Controls.Add(Field("Product", cmbProduct), 1, 0);
            selectors.Controls.Add(Field("Quantity", numQuantity), 2, 0);
            saleCard.Controls.Add(selectors);
            saleCard.Resize += (_, _) => selectors.Width = Math.Max(300, saleCard.ClientSize.Width - 44);

            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.SelectedIndexChanged += (_, _) => UpdateStockLabel();
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000000;
            numQuantity.Value = 1;

            lblStock.Location = new Point(23, 146);
            lblStock.Size = new Size(420, 24);
            lblStock.ForeColor = muted;
            saleCard.Controls.Add(lblStock);

            ModernButton add = Button("Add to Cart", primary, 140);
            add.Location = new Point(22, 176);
            add.Click += (_, _) => AddToCart();
            saleCard.Controls.Add(add);

            ConfigureGrid(dgvCart);
            dgvCart.Location = new Point(22, 230);
            dgvCart.Size = new Size(740, 90);
            dgvCart.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            dgvCart.DataSource = cartSource;
            dgvCart.CellFormatting += (_, e) =>
            {
                if (e.Value is decimal d && dgvCart.Columns[e.ColumnIndex].Name is "UnitPrice" or "LineTotal")
                {
                    e.Value = d.ToString("N2") + " TL";
                    e.FormattingApplied = true;
                }
            };
            saleCard.Controls.Add(dgvCart);
            saleCard.Resize += (_, _) => dgvCart.Width = Math.Max(300, saleCard.ClientSize.Width - 44);

            lblTotal.Text = "Grand Total: 0,00 TL";
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.ForeColor = text;
            lblTotal.Location = new Point(22, 335);
            lblTotal.Size = new Size(350, 30);
            saleCard.Controls.Add(lblTotal);

            FlowLayoutPanel actions = new()
            {
                Location = new Point(22, 375),
                Height = 55,
                Width = 740,

                Anchor = AnchorStyles.Top |
             AnchorStyles.Left |
             AnchorStyles.Right,

                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,

                BackColor = Color.White
            };
            ModernButton complete = Button("Complete Sale", ColorTranslator.FromHtml("#16A34A"), 155);
            ModernButton remove = Button("Remove Selected", ColorTranslator.FromHtml("#DC2626"), 160);
            ModernButton clear = Button("Clear Cart", muted, 115);
            complete.Click += (_, _) => CompleteSale();
            remove.Click += (_, _) => RemoveSelected();
            clear.Click += (_, _) => { cart.Clear(); RefreshCart(); };
            actions.Controls.AddRange(new Control[] { complete, remove, clear });
            saleCard.Controls.Add(actions);

            ModernCard historyCard = Card(495);
            page.Controls.Add(historyCard);
            AddTitle(historyCard, "Sales History", 22, 16);

            TableLayoutPanel filterPanel = new()
            {
                Location = new Point(22, 65),
                Size = new Size(740, 82),

                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,

                ColumnCount = 6,
                RowCount = 1
            };

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 24));

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 17));

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 17));

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 18));

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 12));

            filterPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 12));

            // CUSTOMER FILTER

            cmbFilterCustomer.DropDownStyle =
                ComboBoxStyle.DropDownList;

            filterPanel.Controls.Add(
                Field("Customer", cmbFilterCustomer), 0, 0);

            // START DATE

            dtpFilterStart.Format =
                DateTimePickerFormat.Short;

            dtpFilterStart.Value =
                DateTime.Today.AddDays(-30);

            filterPanel.Controls.Add(
                Field("Start Date", dtpFilterStart), 1, 0);

            // END DATE

            dtpFilterEnd.Format =
                DateTimePickerFormat.Short;

            dtpFilterEnd.Value =
                DateTime.Today;

            filterPanel.Controls.Add(
                Field("End Date", dtpFilterEnd), 2, 0);

            // APPLY FILTER BUTTON

            btnApplyFilters.Text = "Apply";

            btnApplyFilters.BaseColor = primary;

            btnApplyFilters.HoverColor =
                ControlPaint.Dark(primary);

            btnApplyFilters.BorderRadius = 9;

            btnApplyFilters.Dock = DockStyle.Top;
            btnApplyFilters.Height = 38;
            btnApplyFilters.Margin = new Padding(4, 27, 4, 0);

            btnApplyFilters.Click += (_, _) =>
                ApplySalesFilters();

            filterPanel.Controls.Add(
                btnApplyFilters, 4, 0);

            cmbFilterStatus.DropDownStyle =
            ComboBoxStyle.DropDownList;

            cmbFilterStatus.Items.AddRange(new object[]
            {
            "All Statuses",
            "Completed",
            "Cancelled"
            });

            cmbFilterStatus.SelectedIndex = 0;

            filterPanel.Controls.Add(
                Field("Status", cmbFilterStatus), 3, 0);

            // CLEAR FILTER BUTTON

            btnClearFilters.Text = "Clear";

            btnClearFilters.BaseColor = muted;

            btnClearFilters.HoverColor =
                ControlPaint.Dark(muted);

            btnClearFilters.BorderRadius = 9;

            btnClearFilters.Dock = DockStyle.Top;
            btnClearFilters.Height = 38;
            btnClearFilters.Margin = new Padding(4, 27, 0, 0);

            btnClearFilters.Click += (_, _) =>
                ClearSalesFilters();

            filterPanel.Controls.Add(
                btnClearFilters, 5, 0);

            historyCard.Controls.Add(filterPanel);

            historyCard.Resize += (_, _) =>
            {
                filterPanel.Width =
                    Math.Max(300, historyCard.ClientSize.Width - 44);
            };

            ConfigureGrid(dgvSales);
            dgvSales.Location = new Point(22, 195);
            dgvSales.Size = new Size(740, 255);
            dgvSales.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            dgvSales.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0)
                    return;

                LoadSaleDetails();
                UpdateCancelButton();
            };
            historyCard.Controls.Add(dgvSales);
            historyCard.Resize += (_, _) => dgvSales.Width = Math.Max(300, historyCard.ClientSize.Width - 44);

            ModernCard detailsCard = Card(260);
            page.Controls.Add(detailsCard);
            AddTitle(detailsCard, "Selected Sale Items", 22, 16);
            ConfigureGrid(dgvDetails);
            dgvDetails.Location = new Point(22, 62);
            dgvDetails.Size = new Size(740, 165);
            dgvDetails.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            detailsCard.Controls.Add(dgvDetails);
            detailsCard.Resize += (_, _) => dgvDetails.Width = Math.Max(300, detailsCard.ClientSize.Width - 44);

            btnCancelSale.Text = "Cancel Sale";

            btnCancelSale.BaseColor =
                ColorTranslator.FromHtml("#DC2626");

            btnCancelSale.HoverColor =
                ColorTranslator.FromHtml("#B91C1C");

            btnCancelSale.BorderRadius = 9;

            btnCancelSale.Size = new Size(135, 40);

            btnCancelSale.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnCancelSale.Enabled = false;

            btnCancelSale.Click += (_, _) => CancelSelectedSale();

            historyCard.Controls.Add(btnCancelSale);

            btnViewReceipt.Text = "View Receipt";

            btnViewReceipt.BaseColor = primary;

            btnViewReceipt.HoverColor =
                ControlPaint.Dark(primary);

            btnViewReceipt.BorderRadius = 9;

            btnViewReceipt.Size = new Size(135, 40);

            btnViewReceipt.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            btnViewReceipt.Enabled = false;

            btnViewReceipt.Click += (_, _) => OpenSaleReceipt();

            historyCard.Controls.Add(btnViewReceipt);

            void PositionCancelButton()
            {
                btnCancelSale.Location = new Point(
                    historyCard.ClientSize.Width - btnCancelSale.Width - 22,
                    12);

                btnViewReceipt.Location = new Point(
                    btnCancelSale.Left - btnViewReceipt.Width - 10,
                    12);
            }

            historyCard.Resize += (_, _) => PositionCancelButton();

            PositionCancelButton();
            btnCancelSale.BringToFront();
            btnViewReceipt.BringToFront();

            Panel filterSummary = new()
            {
                Location = new Point(22, 150),
                Size = new Size(740, 35),

                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            lblFilteredCount.Text = "Showing: 0 sales";
            lblFilteredCount.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            lblFilteredCount.ForeColor = muted;
            lblFilteredCount.Location = new Point(0, 7);
            lblFilteredCount.AutoSize = true;

            lblFilteredRevenue.Text = "Revenue: 0,00 TL";
            lblFilteredRevenue.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);
            lblFilteredRevenue.ForeColor =
                ColorTranslator.FromHtml("#16A34A");

            lblFilteredRevenue.AutoSize = true;
            lblFilteredRevenue.Anchor =
                AnchorStyles.Top | AnchorStyles.Right;

            filterSummary.Controls.Add(lblFilteredCount);
            filterSummary.Controls.Add(lblFilteredRevenue);

            void PositionRevenueLabel()
            {
                lblFilteredRevenue.Location = new Point(
                    Math.Max(0,
                        filterSummary.ClientSize.Width -
                        lblFilteredRevenue.Width),
                    7);
            }

            filterSummary.Resize += (_, _) => PositionRevenueLabel();
            lblFilteredRevenue.TextChanged += (_, _) => PositionRevenueLabel();

            historyCard.Controls.Add(filterSummary);

            PositionRevenueLabel();
        }

        private void UpdateCancelButton()
        {
            btnCancelSale.Enabled = false;
            btnViewReceipt.Enabled = false;

            if (dgvSales.CurrentRow == null ||
                !dgvSales.CurrentRow.Selected)
                return;

            string status =
                dgvSales.CurrentRow.Cells["Status"].Value?
                .ToString() ?? string.Empty;

            // Completed sales can be cancelled.
            btnCancelSale.Enabled = status == "Completed";

            // Both completed and cancelled sales have receipts.
            btnViewReceipt.Enabled =
                status == "Completed" || status == "Cancelled";
        }

        private void CancelSelectedSale()
        {
            if (dgvSales.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a sale first.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvSales.CurrentRow.Cells["SaleId"].Value
                is not int saleId)
            {
                MessageBox.Show(
                    "Invalid sale selected.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string status =
                dgvSales.CurrentRow.Cells["Status"].Value?
                .ToString() ?? string.Empty;

            if (status != "Completed")
            {
                MessageBox.Show(
                    "Only completed sales can be cancelled.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string customerName =
                dgvSales.CurrentRow.Cells["CustomerName"].Value?
                .ToString() ?? string.Empty;

            decimal totalAmount = Convert.ToDecimal(
                dgvSales.CurrentRow.Cells["TotalAmount"].Value);

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to cancel Sale #{saleId}?\n\n" +
                $"Customer: {customerName}\n" +
                $"Total Amount: {totalAmount:N2} TL\n\n" +
                "All sold products will be returned to stock.\n\n" +
                "Do you want to continue?",
                "Confirm Sale Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                btnCancelSale.Enabled = false;

                _saleService.CancelSale(saleId);

                MessageBox.Show(
                    $"Sale #{saleId} cancelled successfully.\n\n" +
                    "Product stock quantities have been restored.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // REFRESH DATA

                LoadSales();

                LoadCustomersAndProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sale Cancellation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                LoadSales();
            }
            finally
            {
                btnCancelSale.Enabled = false;
            }
        }
        private ModernCard Card(int height) => new()
        {
            Height = height,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            CornerRadius = 14,
            Margin = new Padding(0, 0, 0, 18)
        };

        private ModernCard StatCard(string title, Label value)
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                CornerRadius = 12,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 12, 0)
            };
            card.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(18, 17),
                AutoSize = true,
                ForeColor = muted,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            value.Location = new Point(18, 47);
            value.Size = new Size(300, 45);
            value.Text = "—";
            value.ForeColor = text;
            value.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            card.Controls.Add(value);
            return card;
        }

        private void AddTitle(Control parent, string title, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = title,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = text,
                Font = new Font("Segoe UI", 15, FontStyle.Bold)
            });
        }

        private static Control Field(string title, Control input)
        {
            Panel panel = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0) };
            Label label = new()
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 25,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            input.Dock = DockStyle.Top;
            input.Font = new Font("Segoe UI", 10);
            panel.Controls.Add(input);
            panel.Controls.Add(label);
            return panel;
        }

        private ModernButton Button(string title, Color color, int width) => new()
        {
            Text = title,
            Size = new Size(width, 40),
            BaseColor = color,
            HoverColor = ControlPaint.Dark(color),
            BorderRadius = 9,
            Margin = new Padding(0, 0, 10, 0)
        };

        private void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 35;
            grid.ColumnHeadersDefaultCellStyle.BackColor = text;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grid.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            grid.DefaultCellStyle.SelectionForeColor = text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = background;
        }

        private void LoadCustomersAndProducts()
        {
            try
            {
                var customers = _customerService.GetAllCustomers()
                    .Where(c => c.IsActive).ToList();
                cmbCustomer.DataSource = customers;
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerId";
                cmbCustomer.SelectedIndex = -1;

                var products = _productService.GetAllProducts()
                    .Where(p => p.IsActive && p.StockQuantity > 0).ToList();
                cmbProduct.DataSource = products;
                cmbProduct.DisplayMember = "Name";
                cmbProduct.ValueMember = "Id";
                cmbProduct.SelectedIndex = -1;
                UpdateStockLabel();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loading Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStockLabel()
        {
            if (cmbProduct.SelectedItem is Product p)
                lblStock.Text = $"Available stock: {p.StockQuantity:N0} | Unit price: {p.SalePrice:N2} TL";
            else
                lblStock.Text = "Select a product to view stock and price.";
        }

        private void AddToCart()
        {
            if (cmbProduct.SelectedItem is not Product product)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            int qty = (int)numQuantity.Value;
            int inCart = cart.Where(i => i.ProductId == product.Id).Sum(i => i.Quantity);
            if (qty > product.StockQuantity - inCart)
            {
                MessageBox.Show("Insufficient available stock for this quantity.");
                return;
            }

            SaleItem? existing = cart.FirstOrDefault(i => i.ProductId == product.Id);
            if (existing != null)
                existing.Quantity += qty;
            else
                cart.Add(new SaleItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = qty,
                    UnitPrice = product.SalePrice
                });

            RefreshCart();
        }

        private void RefreshCart()
        {
            cartSource.DataSource = null;
            cartSource.DataSource = cart.Select(i => new
            {
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.LineTotal
            }).ToList();
            lblTotal.Text = $"Grand Total: {cart.Sum(i => i.LineTotal):N2} TL";
            dgvCart.ClearSelection();
        }

        private void RemoveSelected()
        {
            if (dgvCart.CurrentRow?.DataBoundItem == null) return;
            int id = Convert.ToInt32(dgvCart.CurrentRow.Cells["ProductId"].Value);
            cart.RemoveAll(i => i.ProductId == id);
            RefreshCart();
        }

        private void CompleteSale()
        {
            if (cmbCustomer.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }
            if (cart.Count == 0)
            {
                MessageBox.Show("Add at least one product to the cart.");
                return;
            }

            if (MessageBox.Show(
                $"Complete this sale for {customer.FullName}?\nEstimated total: {cart.Sum(i => i.LineTotal):N2} TL\n\nFinal prices are verified on the server.",
                "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Sale sale = new()
                {
                    CustomerId = customer.CustomerId,
                    Items = cart.Select(i => new SaleItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                };

                int id = _saleService.CreateSale(sale);
                MessageBox.Show($"Sale #{id} completed successfully.", "StockPilot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                cart.Clear();
                RefreshCart();
                LoadCustomersAndProducts();
                LoadSales();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sale Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSales()
        {
            try
            {
                allSales = _saleService.GetAllSales();

                // Keep dashboard-style statistics based on all sales.

                lblTotalSales.Text = allSales
                    .Count(s => s.Status == "Completed")
                    .ToString("N0");

                lblRevenue.Text = allSales
                    .Where(s => s.Status == "Completed")
                    .Sum(s => s.TotalAmount)
                    .ToString("N2") + " TL";

                lblToday.Text = allSales
                    .Count(s =>
                        s.Status == "Completed" &&
                        s.SaleDate.Date == DateTime.UtcNow.Date)
                    .ToString("N0");

                // Preserve applied filters after creating or cancelling a sale.
                if (filtersApplied)
                    ApplySalesFilters();
                else
                    DisplaySales(allSales);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Sales Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadSaleDetails()
        {
            if (dgvSales.CurrentRow?.Cells["SaleId"].Value is not int saleId)
                return;
            try
            {
                dgvDetails.DataSource = _saleService.GetSaleItems(saleId).Select(i => new
                {
                    i.ProductName,
                    i.Quantity,
                    i.UnitPrice,
                    i.LineTotal
                }).ToList();
                if (dgvDetails.Columns["UnitPrice"] is DataGridViewColumn price)
                    price.DefaultCellStyle.Format = "N2";
                if (dgvDetails.Columns["LineTotal"] is DataGridViewColumn total)
                    total.DefaultCellStyle.Format = "N2";
                dgvDetails.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Sale Details Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomerFilter()
        {
            var customers = _customerService
                .GetAllCustomers()
                .OrderBy(c => c.FullName)
                .ToList();

            cmbFilterCustomer.DataSource = null;

            cmbFilterCustomer.DisplayMember = "FullName";
            cmbFilterCustomer.ValueMember = "CustomerId";

            cmbFilterCustomer.DataSource = customers;

            cmbFilterCustomer.SelectedIndex = -1;
        }

        private void DisplaySales(List<Sale> sales)
        {
            dgvSales.DataSource = null;

            dgvSales.DataSource = sales.Select(s => new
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

            if (dgvSales.Columns["SaleDate"] is
                DataGridViewColumn dateColumn)
            {
                dateColumn.DefaultCellStyle.Format =
                    "dd.MM.yyyy HH:mm";
            }

            if (dgvSales.Columns["TotalAmount"] is
                DataGridViewColumn amountColumn)
            {
                amountColumn.DefaultCellStyle.Format =
                    "N2";
            }

            dgvSales.ClearSelection();

            dgvDetails.DataSource = null;

            btnCancelSale.Enabled = false;

            btnViewReceipt.Enabled = false;

            int completedCount = sales.Count(s => s.Status == "Completed");
            decimal filteredRevenue = sales
                .Where(s => s.Status == "Completed")
                .Sum(s => s.TotalAmount);

            lblFilteredCount.Text = $"Showing: {sales.Count:N0} sales ({completedCount:N0} completed)";
            lblFilteredRevenue.Text = $"Revenue: {filteredRevenue:N2} TL";
        }

        private void ApplySalesFilters()
        {
            DateTime startDate =
                dtpFilterStart.Value.Date;

            DateTime endDate =
                dtpFilterEnd.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show(
                    "Start date cannot be later than end date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Convert local date boundaries to UTC.

            DateTime localStart = DateTime.SpecifyKind(
                startDate,
                DateTimeKind.Unspecified);

            DateTime localEndExclusive = DateTime.SpecifyKind(
                endDate.AddDays(1),
                DateTimeKind.Unspecified);

            DateTime utcStart = TimeZoneInfo.ConvertTimeToUtc(
                localStart,
                TimeZoneInfo.Local);

            DateTime utcEndExclusive = TimeZoneInfo.ConvertTimeToUtc(
                localEndExclusive,
                TimeZoneInfo.Local);

            IEnumerable<Sale> filteredSales = allSales
                .Where(s =>
                    s.SaleDate >= utcStart &&
                    s.SaleDate < utcEndExclusive);

            if (cmbFilterCustomer.SelectedItem is Customer customer)
            {
                filteredSales = filteredSales.Where(s =>
                    s.CustomerId == customer.CustomerId);
            }

            string selectedStatus = cmbFilterStatus.SelectedItem?.ToString() ?? "All Statuses";
            if (selectedStatus != "All Statuses")
                filteredSales = filteredSales.Where(s => s.Status == selectedStatus);

            filtersApplied = true;
            DisplaySales(filteredSales.ToList());
        }

        private void ClearSalesFilters()
        {
            cmbFilterCustomer.SelectedIndex = -1;
            cmbFilterStatus.SelectedIndex = 0;

            dtpFilterStart.Value =
                DateTime.Today.AddDays(-30);

            dtpFilterEnd.Value =
                DateTime.Today;

            filtersApplied = false;
            DisplaySales(allSales);
        }

        private void OpenSaleReceipt()
        {
            if (dgvSales.CurrentRow == null ||
                !dgvSales.CurrentRow.Selected)
            {
                MessageBox.Show(
                    "Please select a sale first.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (dgvSales.CurrentRow.Cells["SaleId"].Value
                is not int saleId)
            {
                MessageBox.Show(
                    "Invalid sale selected.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // Get the selected sale from our current data.
                Sale? selectedSale = allSales
                    .FirstOrDefault(s => s.SaleId == saleId);

                if (selectedSale == null)
                {
                    MessageBox.Show(
                        "Sale not found.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Get products belonging to this sale.
                List<SaleItem> saleItems =
                    _saleService.GetSaleItems(saleId);

                if (saleItems.Count == 0)
                {
                    MessageBox.Show(
                        "No items found for this sale.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Open receipt window.
                using SaleReceiptForm receiptForm =
                    new SaleReceiptForm(selectedSale, saleItems);

                receiptForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Receipt Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
