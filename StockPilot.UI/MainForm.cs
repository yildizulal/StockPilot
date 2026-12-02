using StockPilot.UI.Theme;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StockPilot.UI
{
    public partial class MainForm : Form
    {
        // =====================================
        // MAIN CONTROLS
        // =====================================

        private readonly Panel sidebar = new();
        private readonly Panel header = new();
        private readonly Panel contentPanel = new();

        private readonly Label lblPageTitle = new();
        private readonly Label lblPageDescription = new();

        private readonly Dictionary<string, Button> menuButtons = new();

        private Button? activeButton;
        private Form? activeForm;

        // =====================================
        // COLORS
        // =====================================

        private readonly Color sidebarColor = AppTheme.Sidebar;
        private readonly Color primaryColor = AppTheme.Primary;
        private readonly Color primaryHover = AppTheme.PrimaryHover;
        private readonly Color backgroundColor = AppTheme.Background;
        private readonly Color textColor = AppTheme.Text;
        private readonly Color mutedColor = AppTheme.MutedText;

        private readonly Color sidebarHover =
            ColorTranslator.FromHtml("#1E293B");

        private readonly Color sidebarText =
            ColorTranslator.FromHtml("#CBD5E1");

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public MainForm()
        {
            InitializeComponent();

            BuildInterface();

            SetActiveButton(menuButtons["Dashboard"]);

            OpenPage(
                new DashboardForm(),
                "Dashboard",
                "Overview of your inventory performance");
        }

        // =====================================
        // BUILD INTERFACE
        // =====================================

        private void BuildInterface()
        {
            SuspendLayout();

            Text = "StockPilot | Inventory Management";

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            MinimumSize = new Size(1100, 700);

            BackColor = backgroundColor;

            Controls.Clear();

            BuildSidebar();
            BuildHeader();
            BuildContentPanel();

            ResumeLayout(true);
        }

        // =====================================
        // SIDEBAR
        // =====================================

        private void BuildSidebar()
        {
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = AppTheme.SidebarWidth;
            sidebar.BackColor = sidebarColor;

            sidebar.Padding = new Padding(0);

            // BRAND SECTION

            Panel brandPanel = new()
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = sidebarColor
            };

            Label logoIcon = new()
            {
                Text = "◆",
                Font = new Font("Segoe UI Symbol", 22),
                ForeColor = primaryColor,
                Location = new Point(23, 27),
                Size = new Size(35, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label logoText = new()
            {
                Text = "STOCKPILOT",
                Font = new Font(
                    "Segoe UI",
                    18,
                    FontStyle.Bold),

                ForeColor = Color.White,
                Location = new Point(59, 31),
                AutoSize = true
            };

            Label logoSubtitle = new()
            {
                Text = "INVENTORY SYSTEM",
                Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold),

                ForeColor = mutedColor,
                Location = new Point(62, 65),
                AutoSize = true
            };

            brandPanel.Controls.AddRange(new Control[]
            {
                logoIcon,
                logoText,
                logoSubtitle
            });

            // NAVIGATION PANEL

            Panel navigationPanel = new()
            {
                Dock = DockStyle.Fill,
                BackColor = sidebarColor,
                AutoScroll = true
            };

            Label navigationTitle = new()
            {
                Text = "WORKSPACE",
                Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold),

                ForeColor = mutedColor,
                Location = new Point(25, 15),
                AutoSize = true
            };

            navigationPanel.Controls.Add(navigationTitle);

            AddMenuButton(
                navigationPanel,
                "Dashboard",
                "◫",
                50);

            AddMenuButton(
                navigationPanel,
                "Products",
                "▦",
                106);

            AddMenuButton(
                navigationPanel,
                "Categories",
                "▤",
                162);

            AddMenuButton(
                navigationPanel,
                "Stock Movements",
                "⇄",
                218);

            Label managementTitle = new()
            {
                Text = "MANAGEMENT",
                Font = new Font(
                    "Segoe UI",
                    8,
                    FontStyle.Bold),

                ForeColor = mutedColor,
                Location = new Point(25, 295),
                AutoSize = true
            };

            navigationPanel.Controls.Add(managementTitle);

            AddMenuButton(
            navigationPanel,
            "Customers",
            "♙",
            330);

            AddMenuButton(
            navigationPanel,
            "Sales",
            "▣",
            385);

            AddMenuButton(
                navigationPanel,
                "Reports",
                "▥",
                442);

            // FOOTER

            Panel footerPanel = new()
            {
                Dock = DockStyle.Bottom,
                Height = 105,
                BackColor = sidebarColor
            };

            Panel separator = new()
            {
                BackColor = sidebarHover,
                Height = 1,
                Dock = DockStyle.Top
            };

            Label version = new()
            {
                Text = "STOCKPILOT  •  v1.0",
                Font = new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold),

                ForeColor = sidebarText,
                Location = new Point(25, 24),
                AutoSize = true
            };

            Label footerText = new()
            {
                Text = "Inventory Management System",
                Font = new Font("Segoe UI", 8),
                ForeColor = mutedColor,
                Location = new Point(25, 49),
                AutoSize = true
            };

            footerPanel.Controls.Add(separator);
            footerPanel.Controls.Add(version);
            footerPanel.Controls.Add(footerText);

            sidebar.Controls.Add(navigationPanel);
            sidebar.Controls.Add(footerPanel);
            sidebar.Controls.Add(brandPanel);

            Controls.Add(sidebar);
        }

        // =====================================
        // MENU BUTTON
        // =====================================

        private void AddMenuButton(
            Panel parent,
            string text,
            string icon,
            int top,
            bool isComingSoon = false)
        {
            Panel menuContainer = new()
            {
                Location = new Point(12, top),
                Size = new Size(
                    AppTheme.SidebarWidth - 24,
                    46),

                BackColor = sidebarColor
            };

            Panel activeIndicator = new()
            {
                Name = "ActiveIndicator",
                Location = new Point(0, 8),
                Size = new Size(4, 30),
                BackColor = primaryColor,
                Visible = false
            };

            Button button = new()
            {
                Text = $"  {icon}     {text}",

                Dock = DockStyle.Fill,

                FlatStyle = FlatStyle.Flat,

                BackColor = sidebarColor,

                ForeColor = isComingSoon
                    ? ColorTranslator.FromHtml("#64748B")
                    : sidebarText,

                Font = new Font("Segoe UI", 10),

                TextAlign = ContentAlignment.MiddleLeft,

                Cursor = isComingSoon
                    ? Cursors.Default
                    : Cursors.Hand,

                Tag = text
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                isComingSoon ? sidebarColor : sidebarHover;

            if (isComingSoon)
            {
                Label soonLabel = new()
                {
                    Text = "SOON",
                    Font = new Font(
                        "Segoe UI",
                        7,
                        FontStyle.Bold),

                    ForeColor = mutedColor,

                    BackColor = sidebarHover,

                    Size = new Size(43, 19),

                    Location = new Point(
                        menuContainer.Width - 52,
                        13),

                    TextAlign = ContentAlignment.MiddleCenter
                };

                menuContainer.Controls.Add(soonLabel);
                soonLabel.BringToFront();

                button.Cursor = Cursors.No;

                button.ForeColor =
                    ColorTranslator.FromHtml("#94A3B8");

                button.Click += (_, _) =>
                {
                    MessageBox.Show(
                        $"{text} module is coming soon.",
                        "StockPilot",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                };
            }
            else
            {
                button.MouseEnter += (_, _) =>
                {
                    if (activeButton != button)
                    {
                        button.BackColor = sidebarHover;
                    }
                };

                button.MouseLeave += (_, _) =>
                {
                    if (activeButton != button)
                    {
                        button.BackColor = sidebarColor;
                    }
                };

                button.Click += (_, _) =>
                    NavigateToPage(text, button);
            }

            menuContainer.Controls.Add(button);
            menuContainer.Controls.Add(activeIndicator);

            activeIndicator.BringToFront();

            parent.Controls.Add(menuContainer);

            menuButtons[text] = button;
        }

        // =====================================
        // NAVIGATION
        // =====================================

        private void NavigateToPage(
            string page,
            Button button)
        {
            Form? form = null;

            string title = page;
            string description = string.Empty;

            switch (page)
            {
                case "Dashboard":

                    form = new DashboardForm();

                    description =
                        "Overview of your inventory performance";

                    break;

                case "Products":

                    form = new ProductsForm();

                    description =
                        "Manage your products and inventory";

                    break;

                case "Categories":

                    form = new CategoriesForm();

                    description =
                        "Organize your product categories";

                    break;

                case "Stock Movements":

                    form = new StockMovementsForm();

                    description =
                        "Track incoming and outgoing inventory";

                    break;

                case "Customers":

                    form = new CustomersForm();

                    description =
                        "Manage customer information and account status";

                    break;

                case "Sales":

                    form = new SalesForm();

                    description =
                        "Manage sales transactions and customer purchases";

                    break;

                case "Reports":

                    form = new ReportsForm();

                    title = "Reports & Analytics";

                    description =
                        "Analyze your inventory performance";

                    break;

                default:
                    return;
            }

            if (form == null)
                return;

            SetActiveButton(button);

            OpenPage(form, title, description);
        }

        // =====================================
        // ACTIVE MENU
        // =====================================

        private void SetActiveButton(Button button)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = sidebarColor;
                activeButton.ForeColor = sidebarText;

                if (activeButton.Parent?
                    .Controls["ActiveIndicator"] is Panel oldIndicator)
                {
                    oldIndicator.Visible = false;
                }
            }

            activeButton = button;

            activeButton.BackColor = primaryColor;
            activeButton.ForeColor = Color.White;

            if (activeButton.Parent?
                .Controls["ActiveIndicator"] is Panel indicator)
            {
                indicator.Visible = true;
            }
        }

        // =====================================
        // HEADER
        // =====================================

        private void BuildHeader()
        {
            header.Dock = DockStyle.Top;
            header.Height = 92;

            header.BackColor = Color.White;

            // PAGE TITLE

            lblPageTitle.Text = "Dashboard";

            lblPageTitle.Font = new Font(
                "Segoe UI",
                18,
                FontStyle.Bold);

            lblPageTitle.ForeColor = textColor;

            lblPageTitle.Location = new Point(30, 17);
            lblPageTitle.AutoSize = true;

            // PAGE DESCRIPTION

            lblPageDescription.Text =
                "Overview of your inventory performance";

            lblPageDescription.Font =
                new Font("Segoe UI", 9);

            lblPageDescription.ForeColor = mutedColor;

            lblPageDescription.Location = new Point(32, 56);
            lblPageDescription.AutoSize = true;

            // ADMIN BADGE

            Panel adminPanel = new()
            {
                Dock = DockStyle.Right,
                Width = 220,
                BackColor = Color.White
            };

            Label avatar = new()
            {
                Text = "SP",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),

                ForeColor = Color.White,
                BackColor = primaryColor,

                Location = new Point(22, 25),
                Size = new Size(40, 40),

                TextAlign = ContentAlignment.MiddleCenter
            };

            Label adminName = new()
            {
                Text = "Administrator",

                Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold),

                ForeColor = textColor,

                Location = new Point(73, 24),
                AutoSize = true
            };

            Label adminRole = new()
            {
                Text = "System Admin",

                Font = new Font("Segoe UI", 9),

                ForeColor = mutedColor,

                Location = new Point(73, 46),
                AutoSize = true
            };

            adminPanel.Controls.Add(avatar);
            adminPanel.Controls.Add(adminName);
            adminPanel.Controls.Add(adminRole);

            Panel separator = new()
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = AppTheme.Border
            };

            header.Controls.Add(lblPageTitle);
            header.Controls.Add(lblPageDescription);
            header.Controls.Add(adminPanel);
            header.Controls.Add(separator);

            Controls.Add(header);
        }

        // =====================================
        // CONTENT PANEL
        // =====================================

        private void BuildContentPanel()
        {
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = backgroundColor;

            Controls.Add(contentPanel);

            contentPanel.BringToFront();
        }

        // =====================================
        // OPEN CHILD FORM
        // =====================================

        private void OpenPage(
            Form form,
            string pageTitle,
            string description)
        {
            if (activeForm != null)
            {
                contentPanel.Controls.Remove(activeForm);

                activeForm.Close();
                activeForm.Dispose();
            }

            activeForm = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(form);

            lblPageTitle.Text = pageTitle;
            lblPageDescription.Text = description;

            form.Show();
            form.BringToFront();
        }
    }
}