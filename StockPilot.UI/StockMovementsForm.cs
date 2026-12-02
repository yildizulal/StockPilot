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
    public partial class StockMovementsForm : Form
    {
        private readonly StockMovementService _movementService = new();
        private readonly ProductService _productService = new();

        private readonly ComboBox cmbProducts = new();
        private readonly ComboBox cmbMovementType = new();
        private readonly ComboBox cmbFilterProduct = new();
        private readonly NumericUpDown numQuantity = new();
        private readonly TextBox txtDescription = new();
        private readonly Label lblCurrentStock = new();
        private readonly Label lblStatus = new();
        private readonly Label lblMovementCount = new();
        private readonly DataGridView dgvMovements = new();

        private List<Product> products = new();
        private bool loadingProducts;

        public StockMovementsForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadProducts();
            LoadMovements();
        }

        private void BuildInterface()
        {
            SuspendLayout();
            Text = "Stock Movements";
            BackColor = AppTheme.Background;
            Controls.Clear();

            Panel viewport = new()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.Background
            };
            Controls.Add(viewport);

            TableLayoutPanel page = new()
            {
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(24),
                Margin = Padding.Empty,
                AutoSize = false,
                BackColor = AppTheme.Background
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 320));
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 480));
            page.Controls.Add(CreateHeader(), 0, 0);
            page.Controls.Add(CreateMovementCard(), 0, 1);
            page.Controls.Add(CreateHistoryCard(), 0, 2);
            viewport.Controls.Add(page);

            void ResizePage()
            {
                page.Width = Math.Max(850, viewport.ClientSize.Width);
                page.Height = 24 + 95 + 320 + 480 + 24;
            }
            viewport.Resize += (_, _) => ResizePage();
            ResizePage();
            ResumeLayout(true);
        }

        private Control CreateHeader()
        {
            Panel header = new() { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 12) };
            header.Controls.Add(new Label
            {
                Text = "Stock Movement Management",
                Font = AppTheme.PageTitle,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Location = new Point(0, 0)
            });
            header.Controls.Add(new Label
            {
                Text = "Record inventory entries and exits, then review the movement history.",
                Font = AppTheme.Body,
                ForeColor = AppTheme.MutedText,
                AutoSize = true,
                Location = new Point(2, 47)
            });
            return header;
        }

        private Control CreateMovementCard()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 18),
                Padding = new Padding(22),
                BackColor = AppTheme.Surface
            };

            TableLayoutPanel layout = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 5,
                BackColor = AppTheme.Surface,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Label title = new()
            {
                Text = "New Stock Movement",
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(title, 0, 0);
            layout.SetColumnSpan(title, 3);

            layout.Controls.Add(CreateFieldLabel("Product"), 0, 1);
            layout.Controls.Add(CreateFieldLabel("Movement Type"), 1, 1);
            layout.Controls.Add(CreateFieldLabel("Quantity"), 2, 1);

            ConfigureCombo(cmbProducts);
            cmbProducts.SelectedIndexChanged += (_, _) => UpdateCurrentStock();
            layout.Controls.Add(cmbProducts, 0, 2);

            ConfigureCombo(cmbMovementType);
            cmbMovementType.Items.AddRange(new object[] { "IN", "OUT" });
            cmbMovementType.SelectedIndex = 0;
            layout.Controls.Add(cmbMovementType, 1, 2);

            numQuantity.Dock = DockStyle.Fill;
            numQuantity.Margin = new Padding(0, 2, 12, 5);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 1000000;
            numQuantity.Value = 1;
            numQuantity.Font = AppTheme.Body;
            layout.Controls.Add(numQuantity, 2, 2);

            TableLayoutPanel info = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Margin = new Padding(0, 5, 0, 0)
            };
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            lblCurrentStock.Text = "Current Stock: —";
            lblCurrentStock.ForeColor = AppTheme.Primary;
            lblCurrentStock.Font = AppTheme.BodyBold;
            lblCurrentStock.Dock = DockStyle.Fill;
            lblCurrentStock.TextAlign = ContentAlignment.MiddleLeft;
            info.Controls.Add(lblCurrentStock, 0, 0);
            Label descriptionLabel = CreateFieldLabel("Description (optional)");
            descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
            info.Controls.Add(descriptionLabel, 1, 0);
            layout.Controls.Add(info, 0, 3);
            layout.SetColumnSpan(info, 3);

            TableLayoutPanel bottom = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Margin = Padding.Empty
            };
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
            ModernButton btnSave = CreateButton("Save Stock Movement", AppTheme.Primary, AppTheme.PrimaryHover);
            btnSave.Width = 230;
            btnSave.Dock = DockStyle.Left;
            btnSave.Click += BtnSave_Click;
            bottom.Controls.Add(btnSave, 0, 0);

            TableLayoutPanel right = new()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Margin = Padding.Empty
            };
            right.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(0, 0, 12, 5);
            txtDescription.Font = AppTheme.Body;
            txtDescription.MaxLength = 500;
            right.Controls.Add(txtDescription, 0, 0);
            lblStatus.Text = "Ready to create a stock movement.";
            lblStatus.ForeColor = AppTheme.MutedText;
            lblStatus.Font = AppTheme.Small;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            right.Controls.Add(lblStatus, 0, 1);
            bottom.Controls.Add(right, 1, 0);
            layout.Controls.Add(bottom, 0, 4);
            layout.SetColumnSpan(bottom, 3);

            card.Controls.Add(layout);
            return card;
        }

        private Control CreateHistoryCard()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(22),
                BackColor = AppTheme.Surface
            };
            TableLayoutPanel layout = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 73));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Label title = new()
            {
                Text = "Movement History",
                Dock = DockStyle.Fill,
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(title, 0, 0);

            TableLayoutPanel filters = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Margin = Padding.Empty
            };
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            TableLayoutPanel filterInput = new()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                Margin = Padding.Empty
            };
            filterInput.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            filterInput.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            filterInput.Controls.Add(CreateFieldLabel("Filter by Product"), 0, 0);
            ConfigureCombo(cmbFilterProduct);
            cmbFilterProduct.SelectedIndexChanged += (_, _) =>
            {
                if (!loadingProducts) LoadMovements();
            };
            filterInput.Controls.Add(cmbFilterProduct, 0, 1);
            filters.Controls.Add(filterInput, 0, 0);
            ModernButton btnRefresh = CreateButton("Refresh", AppTheme.Primary, AppTheme.PrimaryHover);
            btnRefresh.Margin = new Padding(8, 24, 12, 6);
            btnRefresh.Dock = DockStyle.Fill;
            btnRefresh.Click += (_, _) =>
            {
                LoadProducts();
                LoadMovements();
            };
            filters.Controls.Add(btnRefresh, 1, 0);
            lblMovementCount.ForeColor = AppTheme.MutedText;
            lblMovementCount.Font = AppTheme.Small;
            lblMovementCount.Dock = DockStyle.Fill;
            lblMovementCount.TextAlign = ContentAlignment.MiddleRight;
            filters.Controls.Add(lblMovementCount, 2, 0);
            layout.Controls.Add(filters, 0, 1);

            ConfigureGrid();
            layout.Controls.Add(dgvMovements, 0, 2);
            card.Controls.Add(layout);
            return card;
        }

        private static Label CreateFieldLabel(string text) => new()
        {
            Text = text,
            Dock = DockStyle.Fill,
            Font = AppTheme.BodyBold,
            ForeColor = AppTheme.Text,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 8, 0)
        };

        private static void ConfigureCombo(ComboBox combo)
        {
            combo.Dock = DockStyle.Fill;
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Font = AppTheme.Body;
            combo.Margin = new Padding(0, 2, 12, 5);
        }

        private static ModernButton CreateButton(string text, Color color, Color hover) => new()
        {
            Text = text,
            BaseColor = color,
            HoverColor = hover,
            BorderRadius = 9,
            Height = 42,
            Margin = new Padding(0, 0, 12, 0)
        };

        private void ConfigureGrid()
        {
            dgvMovements.Dock = DockStyle.Fill;
            dgvMovements.Margin = new Padding(0, 8, 0, 0);
            dgvMovements.BackgroundColor = AppTheme.Surface;
            dgvMovements.BorderStyle = BorderStyle.None;
            dgvMovements.ReadOnly = true;
            dgvMovements.AllowUserToAddRows = false;
            dgvMovements.AllowUserToDeleteRows = false;
            dgvMovements.AllowUserToResizeRows = false;
            dgvMovements.RowHeadersVisible = false;
            dgvMovements.MultiSelect = false;
            dgvMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovements.EnableHeadersVisualStyles = false;
            dgvMovements.ColumnHeadersHeight = 44;
            dgvMovements.RowTemplate.Height = 38;
            dgvMovements.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Sidebar;
            dgvMovements.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMovements.ColumnHeadersDefaultCellStyle.Font = AppTheme.BodyBold;
            dgvMovements.DefaultCellStyle.Font = AppTheme.Body;
            dgvMovements.DefaultCellStyle.ForeColor = AppTheme.Text;
            dgvMovements.DefaultCellStyle.BackColor = Color.White;
            dgvMovements.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            dgvMovements.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            dgvMovements.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
            dgvMovements.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                if (dgvMovements.Columns[e.ColumnIndex].Name != "Type") return;
                string type = e.Value?.ToString() ?? "";
                e.CellStyle.ForeColor = type == "IN" ? AppTheme.Success : AppTheme.Danger;
                e.CellStyle.Font = AppTheme.BodyBold;
            };
        }

        private void LoadProducts()
        {
            try
            {
                loadingProducts = true;
                int selectedProductId = (cmbProducts.SelectedItem as Product)?.Id ?? 0;
                int selectedFilterId = (cmbFilterProduct.SelectedItem as Product)?.Id ?? 0;
                products = _productService.GetAllProducts();
                var active = products.Where(p => p.IsActive).ToList();
                cmbProducts.DataSource = null;
                cmbProducts.DisplayMember = nameof(Product.Name);
                cmbProducts.ValueMember = nameof(Product.Id);
                cmbProducts.DataSource = active;
                if (active.Any(p => p.Id == selectedProductId))
                    cmbProducts.SelectedValue = selectedProductId;

                var filters = new List<Product> { new() { Id = 0, Name = "All Products" } };
                filters.AddRange(products);
                cmbFilterProduct.DataSource = null;
                cmbFilterProduct.DisplayMember = nameof(Product.Name);
                cmbFilterProduct.ValueMember = nameof(Product.Id);
                cmbFilterProduct.DataSource = filters;
                cmbFilterProduct.SelectedValue = filters.Any(p => p.Id == selectedFilterId)
                    ? selectedFilterId : 0;
                UpdateCurrentStock();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "Product Loading Error");
            }
            finally
            {
                loadingProducts = false;
            }
        }

        private void UpdateCurrentStock()
        {
            if (cmbProducts.SelectedItem is Product product)
            {
                lblCurrentStock.Text = $"Current Stock: {product.StockQuantity}";
                lblCurrentStock.ForeColor = product.StockQuantity <= product.MinimumStockLevel
                    ? AppTheme.Danger : AppTheme.Primary;
            }
            else
            {
                lblCurrentStock.Text = "Current Stock: —";
                lblCurrentStock.ForeColor = AppTheme.MutedText;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (cmbProducts.SelectedItem is not Product product)
            {
                ShowError("Please select a product.", "Validation");
                return;
            }
            try
            {
                StockMovement movement = new()
                {
                    ProductId = product.Id,
                    MovementType = cmbMovementType.SelectedItem?.ToString() ?? string.Empty,
                    Quantity = (int)numQuantity.Value,
                    Description = txtDescription.Text.Trim()
                };
                _movementService.AddStockMovement(movement);
                lblStatus.Text = "Stock movement saved successfully!";
                lblStatus.ForeColor = AppTheme.Success;
                txtDescription.Clear();
                numQuantity.Value = 1;
                LoadProducts();
                LoadMovements();
                MessageBox.Show("Stock movement completed successfully.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Operation failed.";
                lblStatus.ForeColor = AppTheme.Danger;
                ShowError(ex.Message, "Stock Movement Error");
            }
        }

        private void LoadMovements()
        {
            if (loadingProducts) return;
            try
            {
                List<StockMovement> movements =
                    cmbFilterProduct.SelectedItem is Product selected && selected.Id > 0
                        ? _movementService.GetMovementsByProduct(selected.Id)
                        : _movementService.GetAllMovements();

                var rows = movements.Select(m => new
                {
                    m.Id,
                    Product = m.ProductName,
                    Type = m.MovementType,
                    m.Quantity,
                    m.Description,
                    Date = DateTime.SpecifyKind(m.CreatedAt, DateTimeKind.Utc)
                        .ToLocalTime().ToString("dd.MM.yyyy HH:mm")
                }).ToList();

                dgvMovements.DataSource = null;
                dgvMovements.DataSource = rows;
                dgvMovements.ClearSelection();
                lblMovementCount.Text = $"{rows.Count} movement(s)";
            }
            catch (Exception ex)
            {
                ShowError(ex.Message, "Movement Loading Error");
            }
        }

        private static void ShowError(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}