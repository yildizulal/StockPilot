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
    public partial class CategoriesForm : Form
    {
        private readonly CategoryService _categoryService = new();
        private readonly TextBox txtName = new();
        private readonly TextBox txtDescription = new();
        private readonly TextBox txtSearch = new();
        private readonly DataGridView dgvCategories = new();
        private readonly Label lblSelected = new();
        private readonly Label lblTotal = new();
        private readonly Label lblActive = new();
        private readonly Label lblInactive = new();
        private readonly Panel scrollHost = new();
        private readonly TableLayoutPanel layout = new();
        private int selectedCategoryId;

        public CategoriesForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadCategories();
        }

        private void BuildInterface()
        {
            SuspendLayout();
            Text = "Category Management";
            BackColor = AppTheme.Background;
            Controls.Clear();

            scrollHost.Dock = DockStyle.Fill;
            scrollHost.AutoScroll = true;
            scrollHost.BackColor = AppTheme.Background;
            Controls.Add(scrollHost);

            layout.ColumnCount = 1;
            layout.RowCount = 4;
            layout.Padding = new Padding(24, 20, 24, 24);
            layout.BackColor = AppTheme.Background;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 255));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 380));
            layout.Height = 890;
            layout.Width = Math.Max(790, scrollHost.ClientSize.Width);
            scrollHost.Controls.Add(layout);

            BuildHeader();
            BuildStatistics();
            BuildEditor();
            BuildTable();

            scrollHost.Resize += (_, _) =>
            {
                layout.Width = Math.Max(790, scrollHost.ClientSize.Width);
            };
            ResumeLayout(true);
        }

        private void BuildHeader()
        {
            Panel panel = new() { Dock = DockStyle.Fill, Margin = new Padding(0) };
            panel.Controls.Add(new Label
            {
                Text = "Category Management",
                Font = AppTheme.PageTitle,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Location = new Point(0, 3)
            });
            panel.Controls.Add(new Label
            {
                Text = "Organize, search and manage your product categories",
                Font = AppTheme.Body,
                ForeColor = AppTheme.MutedText,
                AutoSize = true,
                Location = new Point(2, 54)
            });
            layout.Controls.Add(panel, 0, 0);
        }

        private void BuildStatistics()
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
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            cards.Controls.Add(CreateStatCard("TOTAL CATEGORIES", lblTotal, AppTheme.Primary), 0, 0);
            cards.Controls.Add(CreateStatCard("ACTIVE CATEGORIES", lblActive, AppTheme.Success), 1, 0);
            cards.Controls.Add(CreateStatCard("INACTIVE CATEGORIES", lblInactive, AppTheme.Danger), 2, 0);
            layout.Controls.Add(cards, 0, 1);
        }

        private static ModernCard CreateStatCard(string caption, Label value, Color accent)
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
                Location = new Point(0, 14),
                Size = new Size(4, 74)
            };
            Label title = new()
            {
                Text = caption,
                ForeColor = AppTheme.MutedText,
                Font = AppTheme.Small,
                AutoSize = true,
                Location = new Point(19, 18)
            };
            value.Text = "0";
            value.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            value.ForeColor = accent;
            value.AutoSize = true;
            value.Location = new Point(18, 45);
            card.Controls.Add(stripe);
            card.Controls.Add(title);
            card.Controls.Add(value);
            return card;
        }

        private void BuildEditor()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 16),
                Padding = new Padding(18),
                BackColor = AppTheme.Surface,
                CornerRadius = 12
            };
            TableLayoutPanel editor = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(4, 0, 4, 0)
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            editor.Controls.Add(new Label
            {
                Text = "Category Details",
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            }, 0, 0);

            editor.Controls.Add(CreateField("Category Name", txtName), 0, 1);
            editor.Controls.Add(CreateField("Description", txtDescription), 1, 1);

            FlowLayoutPanel actions = new()
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Margin = new Padding(0, 3, 0, 0)
            };
            actions.Controls.Add(CreateButton("Save Category", AppTheme.Primary, BtnSave_Click, 145));
            actions.Controls.Add(CreateButton("Update", ColorTranslator.FromHtml("#0F766E"), BtnUpdate_Click, 105));
            actions.Controls.Add(CreateButton("Clear", AppTheme.MutedText, (_, _) => ClearForm(), 90));
            actions.Controls.Add(CreateButton("Deactivate", AppTheme.Danger, BtnDeactivate_Click, 125));
            actions.Controls.Add(CreateButton("Activate", AppTheme.Success, BtnActivate_Click, 105));
            editor.Controls.Add(actions, 0, 2);
            editor.SetColumnSpan(actions, 2);

            lblSelected.Text = "No category selected";
            lblSelected.Font = AppTheme.Small;
            lblSelected.ForeColor = AppTheme.MutedText;
            lblSelected.Dock = DockStyle.Fill;
            lblSelected.TextAlign = ContentAlignment.MiddleLeft;
            editor.Controls.Add(lblSelected, 0, 3);
            editor.SetColumnSpan(lblSelected, 2);

            card.Controls.Add(editor);
            layout.Controls.Add(card, 0, 2);
        }

        private static Control CreateField(string title, TextBox input)
        {
            TableLayoutPanel field = new()
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(0, 0, 14, 0)
            };
            field.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            field.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            field.Controls.Add(new Label
            {
                Text = title,
                Font = AppTheme.BodyBold,
                ForeColor = AppTheme.Text,
                Dock = DockStyle.Fill
            }, 0, 0);
            input.Font = AppTheme.Body;
            input.Dock = DockStyle.Top;
            input.Margin = new Padding(0, 2, 0, 0);
            field.Controls.Add(input, 0, 1);
            return field;
        }

        private static ModernButton CreateButton(string text, Color color, EventHandler handler, int width)
        {
            ModernButton button = new()
            {
                Text = text,
                Width = width,
                Height = 39,
                BaseColor = color,
                HoverColor = ControlPaint.Dark(color),
                BorderRadius = 9,
                Margin = new Padding(0, 0, 9, 0)
            };
            button.Click += handler;
            return button;
        }

        private void BuildTable()
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(20),
                BackColor = AppTheme.Surface,
                CornerRadius = 12
            };
            TableLayoutPanel tableLayout = new()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel toolbar = new() { Dock = DockStyle.Fill };
            toolbar.Controls.Add(new Label
            {
                Text = "Categories",
                Font = AppTheme.SectionTitle,
                ForeColor = AppTheme.Text,
                AutoSize = true,
                Location = new Point(0, 9)
            });
            txtSearch.PlaceholderText = "Search categories...";
            txtSearch.Font = AppTheme.Body;
            txtSearch.Size = new Size(260, 30);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            toolbar.Controls.Add(txtSearch);
            toolbar.Resize += (_, _) =>
                txtSearch.Location = new Point(Math.Max(220, toolbar.ClientSize.Width - txtSearch.Width), 9);
            txtSearch.TextChanged += (_, _) => LoadCategories();
            tableLayout.Controls.Add(toolbar, 0, 0);

            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.BackgroundColor = AppTheme.Surface;
            dgvCategories.BorderStyle = BorderStyle.None;
            dgvCategories.ReadOnly = true;
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AllowUserToDeleteRows = false;
            dgvCategories.MultiSelect = false;
            dgvCategories.RowHeadersVisible = false;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.EnableHeadersVisualStyles = false;
            dgvCategories.ColumnHeadersHeight = 43;
            dgvCategories.RowTemplate.Height = 38;
            dgvCategories.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Sidebar;
            dgvCategories.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCategories.ColumnHeadersDefaultCellStyle.Font = AppTheme.BodyBold;
            dgvCategories.DefaultCellStyle.Font = AppTheme.Body;
            dgvCategories.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#DBEAFE");
            dgvCategories.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            dgvCategories.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F8FAFC");
            dgvCategories.CellClick += DgvCategories_CellClick;
            dgvCategories.CellFormatting += DgvCategories_CellFormatting;
            tableLayout.Controls.Add(dgvCategories, 0, 1);
            card.Controls.Add(tableLayout);
            layout.Controls.Add(card, 0, 3);
        }

        private void LoadCategories()
        {
            try
            {
                var categories = _categoryService.GetAllCategories();
                lblTotal.Text = categories.Count.ToString();
                lblActive.Text = categories.Count(c => c.IsActive).ToString();
                lblInactive.Text = categories.Count(c => !c.IsActive).ToString();

                string search = txtSearch.Text.Trim();
                if (!string.IsNullOrWhiteSpace(search))
                    categories = categories.Where(c =>
                        c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();

                dgvCategories.DataSource = null;
                dgvCategories.DataSource = categories;
                if (dgvCategories.Columns["CreatedAt"] is DataGridViewColumn date)
                    date.DefaultCellStyle.Format = "dd.MM.yyyy";
                if (dgvCategories.Columns["IsActive"] is DataGridViewColumn active)
                    active.HeaderText = "Active";
                dgvCategories.ClearSelection();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void DgvCategories_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCategories.Rows.Count) return;
            if (dgvCategories.Rows[e.RowIndex].DataBoundItem is not Category category) return;
            if (!category.IsActive)
                dgvCategories.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    ColorTranslator.FromHtml("#F1F5F9");
        }

        private void DgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvCategories.Rows[e.RowIndex].DataBoundItem is not Category category) return;
            selectedCategoryId = category.Id;
            txtName.Text = category.Name;
            txtDescription.Text = category.Description ?? string.Empty;
            lblSelected.Text = $"Selected Category ID: {category.Id}";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                _categoryService.AddCategory(new Category
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                });
                MessageBox.Show("Category successfully added!", "StockPilot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadCategories();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedCategoryId == 0) { ShowError("Please select a category."); return; }
            try
            {
                Category? existing = _categoryService.GetCategoryById(selectedCategoryId);
                if (existing == null) { ShowError("Category not found."); return; }
                _categoryService.UpdateCategory(new Category
                {
                    Id = selectedCategoryId,
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    IsActive = existing.IsActive
                });
                MessageBox.Show("Category successfully updated!", "StockPilot",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadCategories();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnDeactivate_Click(object? sender, EventArgs e)
        {
            if (selectedCategoryId == 0) { ShowError("Please select a category."); return; }
            if (MessageBox.Show("Deactivate selected category?", "StockPilot",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                _categoryService.DeactivateCategory(selectedCategoryId);
                ClearForm();
                LoadCategories();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnActivate_Click(object? sender, EventArgs e)
        {
            if (selectedCategoryId == 0) { ShowError("Please select a category."); return; }
            try
            {
                _categoryService.ActivateCategory(selectedCategoryId);
                ClearForm();
                LoadCategories();
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void ClearForm()
        {
            selectedCategoryId = 0;
            txtName.Clear();
            txtDescription.Clear();
            lblSelected.Text = "No category selected";
            dgvCategories.ClearSelection();
        }

        private static void ShowError(string message) => MessageBox.Show(
            message, "StockPilot - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
