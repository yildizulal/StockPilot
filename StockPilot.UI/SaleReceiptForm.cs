using StockPilot.Entities.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace StockPilot.UI
{
    public partial class SaleReceiptForm : Form
    {
        private readonly Sale _sale;
        private readonly List<SaleItem> _items;
        private readonly PrintDocument _printDocument = new();
        private int _nextPrintItem;
        private bool _printHeader;

        private static readonly Color Primary = ColorTranslator.FromHtml("#2563EB");
        private static readonly Color Muted = ColorTranslator.FromHtml("#64748B");
        private static readonly Color Dark = ColorTranslator.FromHtml("#0F172A");

        public SaleReceiptForm(Sale sale, List<SaleItem> items)
        {
            _sale = sale ?? throw new ArgumentNullException(nameof(sale));
            _items = items ?? throw new ArgumentNullException(nameof(items));

            // Designer is optional: this form creates its UI in code.
            Text = $"Sale Receipt #{_sale.SaleId}";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 740);
            MinimumSize = new Size(640, 550);
            BackColor = ColorTranslator.FromHtml("#F8FAFC");
            Font = new Font("Segoe UI", 10);

            _printDocument.BeginPrint += (_, _) => { _nextPrintItem = 0; _printHeader = true; };
            _printDocument.PrintPage += PrintReceiptPage;
            BuildInterface();
        }

        private DateTime LocalSaleDate
        {
            get
            {
                DateTime utc = _sale.SaleDate.Kind == DateTimeKind.Utc
                    ? _sale.SaleDate
                    : DateTime.SpecifyKind(_sale.SaleDate, DateTimeKind.Utc);
                return utc.ToLocalTime();
            }
        }

        private void BuildInterface()
        {
            Controls.Clear();
            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 74,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(20, 14, 10, 10),
                BackColor = Color.White
            };

            footer.Controls.Add(MakeButton("Print Receipt", Primary, 150, PrintReceipt));
            footer.Controls.Add(MakeButton("Export PDF", ColorTranslator.FromHtml("#16A34A"), 140, ExportReceiptPdf));
            footer.Controls.Add(MakeButton("Close", Muted, 110, Close));

            var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(24) };
            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            scroll.Controls.Add(content);

            AddLabel(content, "STOCKPILOT", 24, true, Primary);
            AddLabel(content, "SALES RECEIPT", 15, true, Dark);
            AddLabel(content, $"Receipt No: #{_sale.SaleId}", 11, true, Dark);
            AddLabel(content, $"Customer: {_sale.CustomerName}", 11, false, Dark);
            AddLabel(content, $"Sale Date: {LocalSaleDate:dd.MM.yyyy HH:mm}", 11, false, Dark);
            AddLabel(content, $"Status: {_sale.Status}", 11, true,
                _sale.Status == "Cancelled" ? Color.Firebrick : Color.ForestGreen);
            AddLabel(content, "PRODUCTS", 13, true, Dark);

            var grid = new DataGridView
            {
                Height = Math.Max(160, Math.Min(460, _items.Count * 35 + 45)),
                Dock = DockStyle.Top,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                DataSource = _items.Select(i => new
                {
                    Product = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Total = i.LineTotal
                }).ToList()
            };
            grid.DataBindingComplete += (_, _) =>
            {
                if (grid.Columns["UnitPrice"] is DataGridViewColumn price)
                    price.DefaultCellStyle.Format = "N2";
                if (grid.Columns["Total"] is DataGridViewColumn total)
                    total.DefaultCellStyle.Format = "N2";
            };
            content.Controls.Add(grid);

            AddLabel(content, $"GRAND TOTAL: {_sale.TotalAmount:N2} TL", 18, true, Primary);
            if (_sale.Status == "Cancelled")
                AddLabel(content, "THIS SALE HAS BEEN CANCELLED", 13, true, Color.Firebrick);
            AddLabel(content, "Thank you for choosing StockPilot!", 10, false, Muted);

            Controls.Add(scroll);
            Controls.Add(footer);
        }

        private static Button MakeButton(string caption, Color color, int width, Action action)
        {
            var button = new Button
            {
                Text = caption,
                Width = width,
                Height = 40,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += (_, _) => action();
            return button;
        }

        private static void AddLabel(TableLayoutPanel parent, string value, float size, bool bold, Color color)
        {
            parent.Controls.Add(new Label
            {
                Text = value,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color,
                AutoSize = true,
                MaximumSize = new Size(560, 0),
                Margin = new Padding(0, 7, 0, 7)
            });
        }

        private void PrintReceipt()
        {
            using var dialog = new PrintDialog { Document = _printDocument, UseEXDialog = true };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try { _printDocument.Print(); }
            catch (Exception ex) { ShowError("Printing Error", ex); }
        }

        private void ExportReceiptPdf()
        {
            using var save = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                AddExtension = true,
                FileName = $"StockPilot_Receipt_{_sale.SaleId}.pdf",
                Title = "Export Sales Receipt"
            };
            if (save.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var pdf = new PrintDocument();
                pdf.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                if (!pdf.PrinterSettings.IsValid)
                {
                    MessageBox.Show(this,
                        "Microsoft Print to PDF is not available. Enable it in Windows Features.",
                        "PDF Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                pdf.PrinterSettings.PrintToFile = true;
                pdf.PrinterSettings.PrintFileName = save.FileName;
                pdf.PrintController = new StandardPrintController();
                pdf.BeginPrint += (_, _) => { _nextPrintItem = 0; _printHeader = true; };
                pdf.PrintPage += PrintReceiptPage;
                pdf.Print();

                if (System.IO.File.Exists(save.FileName))
                    MessageBox.Show(this, "PDF saved successfully.", "StockPilot",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(this,
                        "Printing finished, but the PDF was not found at the selected location. " +
                        "The Windows PDF printer may have asked for a different output path.",
                        "PDF Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { ShowError("PDF Export Error", ex); }
        }

        private void PrintReceiptPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) { e.HasMorePages = false; return; }
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float right = e.MarginBounds.Right;
            float y = e.MarginBounds.Top;
            float bottom = e.MarginBounds.Bottom;
            using var titleFont = new Font("Segoe UI", 19, FontStyle.Bold);
            using var headerFont = new Font("Segoe UI", 11, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 10);
            using var smallFont = new Font("Segoe UI", 9);

            if (_printHeader)
            {
                g.DrawString("STOCKPILOT", titleFont, Brushes.Black, left, y); y += 42;
                g.DrawString("SALES RECEIPT", headerFont, Brushes.Black, left, y); y += 35;
                g.DrawString($"Receipt No: #{_sale.SaleId}", bodyFont, Brushes.Black, left, y); y += 24;
                g.DrawString($"Customer: {_sale.CustomerName}", bodyFont, Brushes.Black, left, y); y += 24;
                g.DrawString($"Date: {LocalSaleDate:dd.MM.yyyy HH:mm}", bodyFont, Brushes.Black, left, y); y += 24;
                g.DrawString($"Status: {_sale.Status}", bodyFont, Brushes.Black, left, y); y += 36;
                _printHeader = false;
            }
            else
            {
                g.DrawString($"Receipt #{_sale.SaleId} (continued)", headerFont, Brushes.Black, left, y);
                y += 35;
            }

            g.DrawLine(Pens.Gray, left, y, right, y); y += 14;
            while (_nextPrintItem < _items.Count)
            {
                if (y + 95 > bottom) { e.HasMorePages = true; return; }
                SaleItem item = _items[_nextPrintItem];
                string name = item.ProductName ?? "Product";
                var nameRect = new RectangleF(left, y, right - left, 42);
                g.DrawString(name, bodyFont, Brushes.Black, nameRect);
                y += 42;
                g.DrawString($"Qty: {item.Quantity}   Unit: {item.UnitPrice:N2} TL   Total: {item.LineTotal:N2} TL",
                    smallFont, Brushes.Black, left, y);
                y += 31;
                _nextPrintItem++;
            }

            if (y + 100 > bottom) { e.HasMorePages = true; return; }
            y += 8;
            g.DrawLine(Pens.Gray, left, y, right, y); y += 22;
            g.DrawString($"GRAND TOTAL: {_sale.TotalAmount:N2} TL", headerFont, Brushes.Black, left, y); y += 35;
            if (_sale.Status == "Cancelled")
                g.DrawString("THIS SALE HAS BEEN CANCELLED", headerFont, Brushes.Red, left, y);
            e.HasMorePages = false;
        }

        private void ShowError(string title, Exception ex)
        {
            MessageBox.Show(this, ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
