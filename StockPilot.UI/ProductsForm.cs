using StockPilot.Business.Services;
using StockPilot.Entities.Models;
using StockPilot.UI.Controls;
using StockPilot.UI.Theme;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StockPilot.UI
{
    public partial class ProductsForm : Form
    {
        private readonly ProductService _productService = new();
        private readonly CategoryService _categoryService = new();

        private readonly TextBox txtName = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtSearch = new();
        private readonly ComboBox cmbCategory = new();
        private readonly NumericUpDown numPurchasePrice = new();
        private readonly NumericUpDown numSalePrice = new();
        private readonly NumericUpDown numStock = new();
        private readonly NumericUpDown numMinimumStock = new();
        private readonly DataGridView dgvProducts = new();

        private readonly Label lblSelected = new();
        private readonly Label lblTotalProducts = new();
        private readonly Label lblActiveProducts = new();
        private readonly Label lblCriticalStock = new();
        private readonly ModernButton btnSave = new();
        private readonly ModernButton btnUpdate = new();
        private readonly ModernButton btnClear = new();
        private readonly ModernButton btnDeactivate = new();
        private readonly ModernButton btnActivate = new();

        private int selectedProductId;
        private bool isLoading;

        public ProductsForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadCategories();
            LoadProducts();
            ClearForm();
        }

        private void BuildInterface()
        {
            Text = "Product Management";
            BackColor = AppTheme.Background;
            Controls.Clear();

            var scroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.Background
            };
            Controls.Add(scroll);

            // The inner panel has a minimum width; on narrower windows the
            // outer panel scrolls horizontally rather than hiding fields.
            var canvas = new Panel
            {
                Location = Point.Empty,
                Width = 980,
                Height = 1010,
                BackColor = AppTheme.Background
            };
            scroll.Controls.Add(canvas);

            var title = new Label
            {
                Text = "Product Management",
                Font = AppTheme.PageTitle,
                ForeColor = AppTheme.Text,
                Location = new Point(24, 20),
                AutoSize = true
            };
            var subtitle = new Label
            {
                Text = "Manage products, prices and inventory",
                Font = AppTheme.Body,
                ForeColor = AppTheme.MutedText,
                Location = new Point(26, 72),
                AutoSize = true
            };
            canvas.Controls.Add(title);
            canvas.Controls.Add(subtitle);

            var stats = BuildStatistics();
            stats.Location = new Point(24, 115);
            canvas.Controls.Add(stats);

            var editor = BuildProductForm();
            editor.Location = new Point(24, 252);
            canvas.Controls.Add(editor);

            var table = BuildProductTable();
            table.Location = new Point(24, 622);
            canvas.Controls.Add(table);

            void ResizeCanvas()
            {
                int width = Math.Max(980, scroll.ClientSize.Width);
                canvas.Width = width;
                int innerWidth = width - 48;
                stats.Width = innerWidth;
                editor.Width = innerWidth;
                table.Width = innerWidth;
            }

            scroll.Resize += (_, _) => ResizeCanvas();
            ResizeCanvas();
        }

        private TableLayoutPanel BuildStatistics()
        {
            var layout = new TableLayoutPanel
            {
                Height = 112,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = AppTheme.Background,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 3; i++)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(CreateStatCard("TOTAL PRODUCTS", lblTotalProducts, AppTheme.Primary), 0, 0);
            layout.Controls.Add(CreateStatCard("ACTIVE PRODUCTS", lblActiveProducts, AppTheme.Success), 1, 0);
            layout.Controls.Add(CreateStatCard("CRITICAL STOCK", lblCriticalStock, AppTheme.Danger), 2, 0);
            return layout;
        }

        private static ModernCard CreateStatCard(string heading, Label value, Color accent)
        {
            var card = new ModernCard
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                Padding = Padding.Empty,
                BackColor = AppTheme.Surface
            };
            var stripe = new Panel
            {
                Location = new Point(14, 16),
                Size = new Size(4, 78),
                BackColor = accent
            };
            var label = new Label
            {
                Text = heading,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.MutedText,
                Location = new Point(30, 18),
                AutoSize = true
            };
            value.Text = "0";
            value.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            value.ForeColor = accent;
            value.Location = new Point(30, 47);
            value.AutoSize = true;
            card.Controls.Add(stripe);
            card.Controls.Add(label);
            card.Controls.Add(value);
            return card;
        }

        private ModernCard BuildProductForm()
        {
            var card = new ModernCard
            {
                Height = 345,
                BackColor = AppTheme.Surface,
                Padding = Padding.Empty
            };
            card.Controls.Add(new Label
            {
                Text = "Product Details",
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                Location = new Point(22, 15),
                AutoSize = true
            });

            // A four-column grid is resized automatically with the card.
            // Each field occupies two columns in the first row or one in the second.
            var grid = new TableLayoutPanel
            {
                Location = new Point(22, 60),
                Height = 162,
                ColumnCount = 4,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 4; i++)
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));

            ConfigureTextBox(txtName);
            ConfigureTextBox(txtBarcode);
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = AppTheme.Body;
            cmbCategory.Dock = DockStyle.Top;
            cmbCategory.Height = 32;
            ConfigureNumeric(numPurchasePrice, true);
            ConfigureNumeric(numSalePrice, true);
            ConfigureNumeric(numStock, false);
            ConfigureNumeric(numMinimumStock, false);

            AddField(grid, "Product Name", txtName, 0, 0, 1);
            AddField(grid, "Barcode", txtBarcode, 1, 0, 1);
            AddField(grid, "Category", cmbCategory, 2, 0, 2);
            AddField(grid, "Purchase Price", numPurchasePrice, 0, 1, 1);
            AddField(grid, "Sale Price", numSalePrice, 1, 1, 1);
            AddField(grid, "Stock Quantity", numStock, 2, 1, 1);
            AddField(grid, "Minimum Stock", numMinimumStock, 3, 1, 1);
            card.Controls.Add(grid);

            var buttons = new TableLayoutPanel
            {
                Location = new Point(22, 237),
                Height = 46,
                ColumnCount = 5,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            for (int i = 0; i < 5; i++)
                buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            SetupButton(btnSave, "Save Product", AppTheme.Primary, AppTheme.PrimaryHover);
            SetupButton(btnUpdate, "Update", ColorTranslator.FromHtml("#0F766E"), ColorTranslator.FromHtml("#115E59"));
            SetupButton(btnClear, "Clear", AppTheme.MutedText, ColorTranslator.FromHtml("#475569"));
            SetupButton(btnDeactivate, "Deactivate", AppTheme.Danger, ColorTranslator.FromHtml("#B91C1C"));
            SetupButton(btnActivate, "Activate", AppTheme.Success, ColorTranslator.FromHtml("#15803D"));

            buttons.Controls.Add(btnSave, 0, 0);
            buttons.Controls.Add(btnUpdate, 1, 0);
            buttons.Controls.Add(btnClear, 2, 0);
            buttons.Controls.Add(btnDeactivate, 3, 0);
            buttons.Controls.Add(btnActivate, 4, 0);
            card.Controls.Add(buttons);

            lblSelected.Text = "No product selected";
            lblSelected.Font = AppTheme.Small;
            lblSelected.ForeColor = AppTheme.MutedText;
            lblSelected.Location = new Point(24, 297);
            lblSelected.AutoSize = true;
            card.Controls.Add(lblSelected);

            card.Resize += (_, _) =>
            {
                grid.Width = Math.Max(0, card.ClientSize.Width - 44);
                buttons.Width = Math.Max(0, card.ClientSize.Width - 44);
            };

            btnSave.Click += BtnSave_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnClear.Click += (_, _) => ClearForm();
            btnDeactivate.Click += BtnDeactivate_Click;
            btnActivate.Click += BtnActivate_Click;
            return card;
        }

        private static void AddField(TableLayoutPanel grid, string caption, Control control,
            int column, int row, int columnSpan)
        {
            var holder = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 14, 0) };
            var label = new Label
            {
                Text = caption,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = AppTheme.Text,
                Dock = DockStyle.Top,
                Height = 26
            };
            control.Dock = DockStyle.Top;
            holder.Controls.Add(control);
            holder.Controls.Add(label);
            // Docking order: label is top, input follows beneath it.
            holder.Controls.SetChildIndex(label, 0);
            grid.Controls.Add(holder, column, row);
            if (columnSpan > 1) grid.SetColumnSpan(holder, columnSpan);
        }

        private static void ConfigureTextBox(TextBox textbox)
        {
            textbox.Font = AppTheme.Body;
            textbox.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void ConfigureNumeric(NumericUpDown numeric, bool isPrice)
        {
            numeric.Font = AppTheme.Body;
            numeric.Minimum = 0;
            numeric.Maximum = 100000000;
            numeric.DecimalPlaces = isPrice ? 2 : 0;
            numeric.ThousandsSeparator = true;
            numeric.Increment = 1;
        }

        private static void SetupButton(ModernButton button, string text, Color color, Color hover)
        {
            button.Text = text;
            button.BaseColor = color;
            button.HoverColor = hover;
            button.BorderRadius = 9;
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(0, 0, 10, 0);
            button.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private ModernCard BuildProductTable()
        {
            var card = new ModernCard
            {
                Height = 360,
                BackColor = AppTheme.Surface,
                Padding = Padding.Empty
            };
            card.Controls.Add(new Label
            {
                Text = "Products",
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                Location = new Point(22, 18),
                AutoSize = true
            });

            txtSearch.PlaceholderText = "Search by product or barcode...";
            txtSearch.Font = AppTheme.Body;
            txtSearch.Location = new Point(22, 61);
            txtSearch.Size = new Size(330, 32);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.TextChanged += (_, _) => { if (!isLoading) LoadProducts(); };
            card.Controls.Add(txtSearch);

            dgvProducts.Location = new Point(22, 110);
            dgvProducts.Size = new Size(890, 228);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvProducts.ColumnHeadersHeight = 42;
            dgvProducts.RowTemplate.Height = 36;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Sidebar;
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvProducts.DefaultCellStyle.Font = AppTheme.Body;
            dgvProducts.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            dgvProducts.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
            dgvProducts.CellClick += DgvProducts_CellClick;
            dgvProducts.CellFormatting += DgvProducts_CellFormatting;
            card.Controls.Add(dgvProducts);
            card.Resize += (_, _) => dgvProducts.Width = Math.Max(0, card.ClientSize.Width - 44);
            return card;
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryService.GetAllCategories()
                    .Where(c => c.IsActive).ToList();
                cmbCategory.DataSource = null;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
                cmbCategory.DataSource = categories;
                cmbCategory.SelectedIndex = -1;
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void LoadProducts()
        {
            try
            {
                isLoading = true;
                var products = _productService.GetAllProducts();
                lblTotalProducts.Text = products.Count.ToString();
                lblActiveProducts.Text = products.Count(p => p.IsActive).ToString();
                lblCriticalStock.Text = products.Count(p => p.IsActive &&
                    p.StockQuantity <= p.MinimumStockLevel).ToString();

                string search = txtSearch.Text.Trim();
                if (!string.IsNullOrWhiteSpace(search))
                    products = products.Where(p =>
                        (p.Name?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (p.Barcode?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

                dgvProducts.DataSource = null;
                dgvProducts.DataSource = products;
                if (dgvProducts.Columns["CategoryId"] is DataGridViewColumn categoryId)
                    categoryId.Visible = false;
                if (dgvProducts.Columns["PurchasePrice"] is DataGridViewColumn purchase)
                    purchase.DefaultCellStyle.Format = "N2";
                if (dgvProducts.Columns["SalePrice"] is DataGridViewColumn sale)
                    sale.DefaultCellStyle.Format = "N2";
                if (dgvProducts.Columns["CreatedAt"] is DataGridViewColumn created)
                    created.DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvProducts.ClearSelection();
            }
            catch (Exception ex) { ShowError(ex.Message); }
            finally { isLoading = false; }
        }

        private void DgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
                return;

            selectedProductId = product.Id;
            txtName.Text = product.Name;
            txtBarcode.Text = product.Barcode;
            numPurchasePrice.Value = Clamp(numPurchasePrice, product.PurchasePrice);
            numSalePrice.Value = Clamp(numSalePrice, product.SalePrice);
            numStock.Value = Clamp(numStock, product.StockQuantity);
            numMinimumStock.Value = Clamp(numMinimumStock, product.MinimumStockLevel);
            cmbCategory.SelectedValue = product.CategoryId;
            numStock.Enabled = false; // Existing stock changes only through Stock Movements.
            lblSelected.Text = $"Selected Product ID: {product.Id}  •  {(product.IsActive ? "Active" : "Inactive")}";
            UpdateActionButtons(product.IsActive);
        }

        private static decimal Clamp(NumericUpDown control, decimal value) =>
            Math.Min(control.Maximum, Math.Max(control.Minimum, value));

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (selectedProductId != 0)
            {
                ShowError("Clear the selection before adding a new product.");
                return;
            }
            try
            {
                _productService.AddProduct(GetProductFromForm());
                MessageBox.Show("Product successfully added!", "StockPilot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedProductId == 0) { ShowError("Please select a product."); return; }
            try
            {
                Product? existing = _productService.GetProductById(selectedProductId);
                if (existing == null) { ShowError("Product not found."); return; }
                Product product = GetProductFromForm();
                product.Id = selectedProductId;
                product.IsActive = existing.IsActive;
                product.StockQuantity = existing.StockQuantity; // Prevent accidental stock overwrite.
                _productService.UpdateProduct(product);
                MessageBox.Show("Product successfully updated!", "StockPilot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnDeactivate_Click(object? sender, EventArgs e)
        {
            if (selectedProductId == 0) { ShowError("Please select a product."); return; }
            if (MessageBox.Show("Deactivate selected product?", "StockPilot",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _productService.DeactivateProduct(selectedProductId);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnActivate_Click(object? sender, EventArgs e)
        {
            if (selectedProductId == 0) { ShowError("Please select a product."); return; }
            try
            {
                _productService.ActivateProduct(selectedProductId);
                ClearForm();
                LoadProducts();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private Product GetProductFromForm()
        {
            if (cmbCategory.SelectedValue is not int categoryId)
                throw new ArgumentException("Please select a category.");
            return new Product
            {
                Name = txtName.Text.Trim(),
                Barcode = txtBarcode.Text.Trim(),
                PurchasePrice = numPurchasePrice.Value,
                SalePrice = numSalePrice.Value,
                StockQuantity = (int)numStock.Value,
                MinimumStockLevel = (int)numMinimumStock.Value,
                CategoryId = categoryId,
                IsActive = true
            };
        }

        private void DgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProducts.Rows[e.RowIndex].DataBoundItem is not Product product)
                return;
            if (product.IsActive && product.StockQuantity <= product.MinimumStockLevel)
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    ColorTranslator.FromHtml("#FEE2E2");
            else if (!product.IsActive)
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    ColorTranslator.FromHtml("#F1F5F9");
            else
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
        }

        private void ClearForm()
        {
            selectedProductId = 0;
            txtName.Clear();
            txtBarcode.Clear();
            numPurchasePrice.Value = 0;
            numSalePrice.Value = 0;
            numStock.Value = 0;
            numMinimumStock.Value = 0;
            numStock.Enabled = true; // Fix: allow stock input when creating the next product.
            numStock.ReadOnly = false;
            numStock.Increment = 1;
            cmbCategory.SelectedIndex = -1;
            lblSelected.Text = "No product selected";
            dgvProducts.ClearSelection();
            UpdateActionButtons(null);
        }

        private void UpdateActionButtons(bool? isActive)
        {
            btnSave.Enabled = isActive == null;
            btnUpdate.Enabled = isActive != null;
            btnDeactivate.Enabled = isActive == true;
            btnActivate.Enabled = isActive == false;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "StockPilot - Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
