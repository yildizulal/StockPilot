using System.Drawing;

namespace StockPilot.UI.Theme
{
    public static class AppTheme
    {
        // =====================================
        // COLORS
        // =====================================

        public static readonly Color Primary =
            ColorTranslator.FromHtml("#2563EB");

        public static readonly Color PrimaryHover =
            ColorTranslator.FromHtml("#1D4ED8");

        public static readonly Color Sidebar =
            ColorTranslator.FromHtml("#0F172A");

        public static readonly Color Background =
            ColorTranslator.FromHtml("#F8FAFC");

        public static readonly Color Surface =
            Color.White;

        public static readonly Color Text =
            ColorTranslator.FromHtml("#111827");

        public static readonly Color MutedText =
            ColorTranslator.FromHtml("#64748B");

        public static readonly Color Success =
            ColorTranslator.FromHtml("#16A34A");

        public static readonly Color Danger =
            ColorTranslator.FromHtml("#DC2626");

        public static readonly Color Warning =
            ColorTranslator.FromHtml("#F59E0B");

        public static readonly Color Border =
            ColorTranslator.FromHtml("#E2E8F0");

        // =====================================
        // FONTS
        // =====================================

        public static Font PageTitle =>
            new Font("Segoe UI", 22, FontStyle.Bold);

        public static Font SectionTitle =>
            new Font("Segoe UI", 15, FontStyle.Bold);

        public static Font Body =>
            new Font("Segoe UI", 10);

        public static Font BodyBold =>
            new Font("Segoe UI", 10, FontStyle.Bold);

        public static Font Small =>
            new Font("Segoe UI", 9);

        // =====================================
        // SPACING
        // =====================================

        public const int SidebarWidth = 240;

        public const int PagePadding = 25;

        public const int CardPadding = 20;

        public const int ControlHeight = 38;

        public const int ButtonHeight = 42;
    }
}