using StockPilot.UI.Theme;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace StockPilot.UI.Controls
{
    public class ModernCard : Panel
    {
        private int _cornerRadius = 14;

        [DesignerSerializationVisibility(
    DesignerSerializationVisibility.Hidden)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = Math.Max(0, value);
                UpdateCardRegion();
                Invalidate();
            }
        }

        public ModernCard()
        {
            BackColor = AppTheme.Surface;

            Padding = new Padding(20);

            DoubleBuffered = true;

            Resize += (_, _) => UpdateCardRegion();

            UpdateCardRegion();
        }

        private void UpdateCardRegion()
        {
            if (Width <= 0 || Height <= 0)
                return;

            Rectangle rect = new(
                0,
                0,
                Width,
                Height);

            using GraphicsPath path =
                CreateRoundedPath(rect, _cornerRadius);

            Region? oldRegion = Region;

            Region = new Region(path);

            oldRegion?.Dispose();

            Invalidate();
        }

        private static GraphicsPath CreateRoundedPath(
            Rectangle rect,
            int radius)
        {
            GraphicsPath path = new();

            int diameter = Math.Min(
                radius * 2,
                Math.Min(rect.Width, rect.Height));

            if (diameter <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(
                rect.Left,
                rect.Top,
                diameter,
                diameter,
                180,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Top,
                diameter,
                diameter,
                270,
                90);

            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);

            path.AddArc(
                rect.Left,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);

            path.CloseFigure();

            return path;
        }
    }
}