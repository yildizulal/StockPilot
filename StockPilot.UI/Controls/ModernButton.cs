using StockPilot.UI.Theme;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace StockPilot.UI.Controls
{
    public class ModernButton : Button
    {
        private int _borderRadius = 10;

        private Color _baseColor = AppTheme.Primary;
        private Color _hoverColor = AppTheme.PrimaryHover;

        [DesignerSerializationVisibility(
    DesignerSerializationVisibility.Hidden)]
        public int BorderRadius
        {
            get => _borderRadius;
            set
            {
                _borderRadius = Math.Max(0, value);
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(
    DesignerSerializationVisibility.Hidden)]
        public Color BaseColor
        {
            get => _baseColor;
            set
            {
                _baseColor = value;
                BackColor = value;
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(
    DesignerSerializationVisibility.Hidden)]
        public Color HoverColor
        {
            get => _hoverColor;
            set => _hoverColor = value;
        }

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;

            FlatAppearance.BorderSize = 0;

            BackColor = _baseColor;
            ForeColor = Color.White;

            Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold);

            Cursor = Cursors.Hand;

            Size = new Size(160, 42);

            UseVisualStyleBackColor = false;

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer,
                true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);

            BackColor = _hoverColor;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            BackColor = _baseColor;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            pevent.Graphics.Clear(Parent?.BackColor ?? AppTheme.Background);

            Rectangle rect = new(
                0,
                0,
                Width - 1,
                Height - 1);

            using GraphicsPath path =
                CreateRoundedPath(rect, _borderRadius);

            using SolidBrush brush =
                new(BackColor);

            pevent.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(
                pevent.Graphics,
                Text,
                Font,
                rect,
                ForeColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis);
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