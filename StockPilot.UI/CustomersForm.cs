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
    public partial class CustomersForm : Form
    {
        // =====================================
        // SERVICES
        // =====================================

        private readonly CustomerService _customerService = new();

        private int selectedCustomerId = 0;

        // =====================================
        // CONTROLS
        // =====================================

        private readonly TextBox txtFullName = new();
        private readonly TextBox txtEmail = new();
        private readonly TextBox txtPhone = new();
        private readonly TextBox txtAddress = new();
        private readonly TextBox txtSearch = new();

        private readonly DataGridView dgvCustomers = new();

        private readonly Label lblTotalCustomers = new();
        private readonly Label lblActiveCustomers = new();
        private readonly Label lblInactiveCustomers = new();
        private readonly Label lblSelectedCustomer = new();

        private readonly ModernButton btnSave = new();
        private readonly ModernButton btnUpdate = new();
        private readonly ModernButton btnActivate = new();
        private readonly ModernButton btnDeactivate = new();
        private readonly ModernButton btnClear = new();

        private readonly TableLayoutPanel cardsLayout = new();
        private readonly TableLayoutPanel fieldsLayout = new();

        private readonly ModernCard formCard = new();
        private readonly ModernCard tableCard = new();

        private readonly Panel content = new();

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public CustomersForm()
        {
            InitializeComponent();

            BuildInterface();

            LoadCustomers();
        }

        // =====================================
        // BUILD INTERFACE
        // =====================================

        private void BuildInterface()
        {
            SuspendLayout();

            Text = "Customers Management";

            BackColor = AppTheme.Background;

            Controls.Clear();

            Panel scrollPanel = new()
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = AppTheme.Background
            };

            Controls.Add(scrollPanel);

            content.Location = new Point(0, 0);
            content.Width = 1100;
            content.Height = 1120;
            content.BackColor = AppTheme.Background;

            scrollPanel.Controls.Add(content);

            BuildPageTitle();
            BuildStatistics();
            BuildCustomerForm();
            BuildCustomerTable();

            scrollPanel.Resize += (_, _) =>
            {
                int width = Math.Max(
                    850,
                    scrollPanel.ClientSize.Width);

                content.Width = width;

                ResizeLayout();
            };

            content.Width = Math.Max(
                850,
                scrollPanel.ClientSize.Width);

            ResizeLayout();

            ResumeLayout(true);
        }

        // =====================================
        // PAGE TITLE
        // =====================================

        private void BuildPageTitle()
        {
            Label title = new()
            {
                Text = "Customer Management",
                Font = new Font(
                    "Segoe UI",
                    22,
                    FontStyle.Bold),

                ForeColor = AppTheme.Text,

                Location = new Point(30, 25),
                AutoSize = true
            };

            Label subtitle = new()
            {
                Text = "Manage customer information and account status",
                Font = new Font("Segoe UI", 10),
                ForeColor = AppTheme.MutedText,
                Location = new Point(32, 76),
                AutoSize = true
            };

            content.Controls.Add(title);
            content.Controls.Add(subtitle);
        }

        // =====================================
        // STATISTICS
        // =====================================

        private void BuildStatistics()
        {
            cardsLayout.Name = "cardsLayout";

            cardsLayout.Location = new Point(30, 130);
            cardsLayout.Size = new Size(1040, 120);

            cardsLayout.ColumnCount = 3;
            cardsLayout.RowCount = 1;

            cardsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.333f));

            cardsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.333f));

            cardsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.334f));

            cardsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            cardsLayout.Controls.Add(
                CreateStatCard(
                    "TOTAL CUSTOMERS",
                    lblTotalCustomers,
                    AppTheme.Primary),
                0,
                0);

            cardsLayout.Controls.Add(
                CreateStatCard(
                    "ACTIVE CUSTOMERS",
                    lblActiveCustomers,
                    AppTheme.Success),
                1,
                0);

            cardsLayout.Controls.Add(
                CreateStatCard(
                    "INACTIVE CUSTOMERS",
                    lblInactiveCustomers,
                    AppTheme.Danger),
                2,
                0);

            content.Controls.Add(cardsLayout);
        }

        private ModernCard CreateStatCard(
            string title,
            Label valueLabel,
            Color accentColor)
        {
            ModernCard card = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
                BackColor = AppTheme.Surface,
                CornerRadius = 12,
                Padding = new Padding(20)
            };

            Panel accent = new()
            {
                BackColor = accentColor,
                Location = new Point(20, 20),
                Size = new Size(5, 68)
            };

            Label titleLabel = new()
            {
                Text = title,
                ForeColor = AppTheme.MutedText,
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold),

                Location = new Point(40, 22),
                AutoSize = true
            };

            valueLabel.Text = "0";

            valueLabel.Font = new Font(
                "Segoe UI",
                24,
                FontStyle.Bold);

            valueLabel.ForeColor = AppTheme.Text;
            valueLabel.Location = new Point(40, 49);
            valueLabel.AutoSize = true;

            card.Controls.Add(accent);
            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);

            return card;
        }

        // =====================================
        // CUSTOMER FORM
        // =====================================

        private void BuildCustomerForm()
        {
            formCard.Name = "formCard";

            formCard.Location = new Point(30, 280);
            formCard.Size = new Size(1040, 340);

            formCard.BackColor = AppTheme.Surface;
            formCard.CornerRadius = 14;

            Label title = new()
            {
                Text = "Customer Details",
                Font = new Font(
                    "Segoe UI",
                    15,
                    FontStyle.Bold),

                ForeColor = AppTheme.Text,

                Location = new Point(24, 20),
                AutoSize = true
            };

            lblSelectedCustomer.Text = "New Customer";
            lblSelectedCustomer.ForeColor = AppTheme.MutedText;
            lblSelectedCustomer.Font = new Font("Segoe UI", 9);
            lblSelectedCustomer.Location = new Point(25, 55);
            lblSelectedCustomer.AutoSize = true;

            fieldsLayout.Location = new Point(24, 95);
            fieldsLayout.Size = new Size(990, 145);

            fieldsLayout.ColumnCount = 2;
            fieldsLayout.RowCount = 2;

            fieldsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            fieldsLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            fieldsLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            ConfigureTextBox(txtFullName, 150);
            ConfigureTextBox(txtEmail, 150);
            ConfigureTextBox(txtPhone, 30);
            ConfigureTextBox(txtAddress, 500);

            fieldsLayout.Controls.Add(
                CreateField("Full Name *", txtFullName),
                0,
                0);

            fieldsLayout.Controls.Add(
                CreateField("Email Address", txtEmail),
                1,
                0);

            fieldsLayout.Controls.Add(
                CreateField("Phone Number", txtPhone),
                0,
                1);

            fieldsLayout.Controls.Add(
                CreateField("Address", txtAddress),
                1,
                1);

            FlowLayoutPanel actions = new()
            {
                Name = "actions",
                Location = new Point(24, 265),
                Size = new Size(990, 52),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true
            };

            ConfigureButton(
                btnSave,
                "Save Customer",
                AppTheme.Primary,
                155);

            ConfigureButton(
                btnUpdate,
                "Update",
                AppTheme.PrimaryHover,
                125);

            ConfigureButton(
                btnActivate,
                "Activate",
                AppTheme.Success,
                125);

            ConfigureButton(
                btnDeactivate,
                "Deactivate",
                AppTheme.Danger,
                135);

            ConfigureButton(
                btnClear,
                "Clear",
                AppTheme.MutedText,
                110);

            btnSave.Click += (_, _) => SaveCustomer();
            btnUpdate.Click += (_, _) => UpdateCustomer();
            btnActivate.Click += (_, _) => ChangeStatus(true);
            btnDeactivate.Click += (_, _) => ChangeStatus(false);
            btnClear.Click += (_, _) => ClearForm();

            actions.Controls.AddRange(new Control[]
            {
                btnSave,
                btnUpdate,
                btnActivate,
                btnDeactivate,
                btnClear
            });

            formCard.Controls.AddRange(new Control[]
            {
                title,
                lblSelectedCustomer,
                fieldsLayout,
                actions
            });

            content.Controls.Add(formCard);

            UpdateButtonStates();
        }

        private static Panel CreateField(
            string labelText,
            TextBox textBox)
        {
            Panel panel = new()
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 18, 8)
            };

            Label label = new()
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 22,
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold),

                ForeColor = AppTheme.Text
            };

            textBox.Dock = DockStyle.Top;
            textBox.Height = 32;

            panel.Controls.Add(textBox);
            panel.Controls.Add(label);

            return panel;
        }

        private static void ConfigureTextBox(
            TextBox textBox,
            int maxLength)
        {
            textBox.MaxLength = maxLength;
            textBox.Font = new Font("Segoe UI", 10);
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void ConfigureButton(
            ModernButton button,
            string text,
            Color color,
            int width)
        {
            button.Text = text;
            button.Size = new Size(width, 42);
            button.BaseColor = color;
            button.HoverColor = ControlPaint.Dark(color);
            button.BorderRadius = 9;
            button.Margin = new Padding(0, 0, 10, 0);
        }

        // =====================================
        // CUSTOMER TABLE
        // =====================================

        private void BuildCustomerTable()
        {
            tableCard.Name = "tableCard";

            tableCard.Location = new Point(30, 650);
            tableCard.Size = new Size(1040, 420);

            tableCard.BackColor = AppTheme.Surface;
            tableCard.CornerRadius = 14;

            Label title = new()
            {
                Text = "Customer List",
                Font = new Font(
                    "Segoe UI",
                    15,
                    FontStyle.Bold),

                ForeColor = AppTheme.Text,

                Location = new Point(24, 20),
                AutoSize = true
            };

            txtSearch.Location = new Point(24, 65);
            txtSearch.Size = new Size(320, 34);
            txtSearch.PlaceholderText =
                "Search name, email or phone...";

            txtSearch.Font = new Font("Segoe UI", 10);

            txtSearch.TextChanged += (_, _) =>
                LoadCustomers();

            dgvCustomers.Location = new Point(24, 120);
            dgvCustomers.Size = new Size(990, 270);

            dgvCustomers.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;

            dgvCustomers.ReadOnly = true;

            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;

            dgvCustomers.RowHeadersVisible = false;

            dgvCustomers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvCustomers.MultiSelect = false;

            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCustomers.EnableHeadersVisualStyles = false;

            dgvCustomers.ColumnHeadersHeight = 42;
            dgvCustomers.RowTemplate.Height = 36;

            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor =
                AppTheme.Sidebar;

            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvCustomers.ColumnHeadersDefaultCellStyle.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            dgvCustomers.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvCustomers.DefaultCellStyle.SelectionBackColor =
                ColorTranslator.FromHtml("#DBEAFE");

            dgvCustomers.DefaultCellStyle.SelectionForeColor =
                AppTheme.Text;

            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor =
                ColorTranslator.FromHtml("#F8FAFC");

            dgvCustomers.CellClick += DgvCustomers_CellClick;

            dgvCustomers.DataBindingComplete += (_, _) =>
                FormatCustomerTable();

            tableCard.Controls.AddRange(new Control[]
            {
                title,
                txtSearch,
                dgvCustomers
            });

            content.Controls.Add(tableCard);
        }

        // =====================================
        // RESPONSIVE LAYOUT
        // =====================================

        private void ResizeLayout()
        {
            int availableWidth = content.Width - 60;

            cardsLayout.Width = availableWidth;

            formCard.Width = availableWidth;
            tableCard.Width = availableWidth;

            fieldsLayout.Width = Math.Max(
                500,
                formCard.ClientSize.Width - 48);

            if (formCard.Controls["actions"] is
                FlowLayoutPanel actions)
            {
                actions.Width =
                    Math.Max(500, formCard.ClientSize.Width - 48);
            }
        }

        // =====================================
        // LOAD CUSTOMERS
        // =====================================

        private void LoadCustomers()
        {
            try
            {
                List<Customer> customers =
                    _customerService.GetAllCustomers();

                lblTotalCustomers.Text =
                    customers.Count.ToString("N0");

                lblActiveCustomers.Text =
                    customers.Count(c => c.IsActive)
                        .ToString("N0");

                lblInactiveCustomers.Text =
                    customers.Count(c => !c.IsActive)
                        .ToString("N0");

                string search = txtSearch.Text.Trim();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    customers = customers
                        .Where(c =>
                            c.FullName.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase) ||

                            (c.Email?.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase)
                                ?? false) ||

                            (c.Phone?.Contains(
                                search,
                                StringComparison.OrdinalIgnoreCase)
                                ?? false))
                        .ToList();
                }

                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;

                dgvCustomers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Customer Loading Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // FORMAT TABLE
        // =====================================

        private void FormatCustomerTable()
        {
            if (dgvCustomers.Columns["CustomerId"] is
                DataGridViewColumn idColumn)
            {
                idColumn.HeaderText = "ID";
                idColumn.FillWeight = 40;
            }

            if (dgvCustomers.Columns["FullName"] is
                DataGridViewColumn nameColumn)
            {
                nameColumn.HeaderText = "Customer Name";
                nameColumn.FillWeight = 130;
            }

            if (dgvCustomers.Columns["Email"] is
                DataGridViewColumn emailColumn)
            {
                emailColumn.HeaderText = "Email";
                emailColumn.FillWeight = 140;
            }

            if (dgvCustomers.Columns["Phone"] is
                DataGridViewColumn phoneColumn)
            {
                phoneColumn.HeaderText = "Phone";
                phoneColumn.FillWeight = 100;
            }

            if (dgvCustomers.Columns["Address"] is
                DataGridViewColumn addressColumn)
            {
                addressColumn.HeaderText = "Address";
                addressColumn.FillWeight = 150;
            }

            if (dgvCustomers.Columns["IsActive"] is
                DataGridViewColumn statusColumn)
            {
                statusColumn.HeaderText = "Active";
                statusColumn.FillWeight = 60;
            }

            if (dgvCustomers.Columns["CreatedAt"] is
                DataGridViewColumn dateColumn)
            {
                dateColumn.HeaderText = "Created At";
                dateColumn.DefaultCellStyle.Format =
                    "dd.MM.yyyy HH:mm";

                dateColumn.FillWeight = 110;
            }

            foreach (DataGridViewRow row in dgvCustomers.Rows)
            {
                if (row.DataBoundItem is not Customer customer)
                    continue;

                if (!customer.IsActive)
                {
                    row.DefaultCellStyle.BackColor =
                        ColorTranslator.FromHtml("#F1F5F9");

                    row.DefaultCellStyle.ForeColor =
                        AppTheme.MutedText;
                }
            }
        }

        // =====================================
        // SELECT CUSTOMER
        // =====================================

        private void DgvCustomers_CellClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvCustomers.Rows[e.RowIndex]
                .DataBoundItem is not Customer customer)
            {
                return;
            }

            selectedCustomerId = customer.CustomerId;

            txtFullName.Text = customer.FullName;
            txtEmail.Text = customer.Email ?? "";
            txtPhone.Text = customer.Phone ?? "";
            txtAddress.Text = customer.Address ?? "";

            lblSelectedCustomer.Text =
                $"Editing Customer #{customer.CustomerId}";

            UpdateButtonStates();
        }

        // =====================================
        // SAVE CUSTOMER
        // =====================================

        private void SaveCustomer()
        {
            try
            {
                Customer customer = new()
                {
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text
                };

                int customerId =
                    _customerService.AddCustomer(customer);

                MessageBox.Show(
                    $"Customer #{customerId} created successfully.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearForm();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Save Customer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // UPDATE CUSTOMER
        // =====================================

        private void UpdateCustomer()
        {
            if (selectedCustomerId <= 0)
                return;

            try
            {
                Customer customer = new()
                {
                    CustomerId = selectedCustomerId,
                    FullName = txtFullName.Text,
                    Email = txtEmail.Text,
                    Phone = txtPhone.Text,
                    Address = txtAddress.Text
                };

                bool updated =
                    _customerService.UpdateCustomer(customer);

                if (!updated)
                {
                    MessageBox.Show(
                        "Customer could not be updated.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                MessageBox.Show(
                    "Customer updated successfully.",
                    "StockPilot",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearForm();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Update Customer Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // CUSTOMER STATUS
        // =====================================

        private void ChangeStatus(bool activate)
        {
            if (selectedCustomerId <= 0)
                return;

            string action = activate
                ? "activate"
                : "deactivate";

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to {action} this customer?",
                "Confirm Customer Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                bool success = activate
                    ? _customerService.ActivateCustomer(
                        selectedCustomerId)
                    : _customerService.DeactivateCustomer(
                        selectedCustomerId);

                if (!success)
                {
                    MessageBox.Show(
                        "Customer status could not be changed.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                ClearForm();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Customer Status Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================
        // CLEAR FORM
        // =====================================

        private void ClearForm()
        {
            selectedCustomerId = 0;

            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();

            lblSelectedCustomer.Text = "New Customer";

            dgvCustomers.ClearSelection();

            UpdateButtonStates();
        }

        // =====================================
        // BUTTON STATES
        // =====================================

        private void UpdateButtonStates()
        {
            bool hasSelection = selectedCustomerId > 0;

            btnSave.Enabled = !hasSelection;
            btnUpdate.Enabled = hasSelection;

            btnActivate.Enabled = hasSelection;
            btnDeactivate.Enabled = hasSelection;
        }
    }
}