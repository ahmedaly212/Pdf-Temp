using DataAccessLayer.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.IO;

namespace CheckAndSendMail.Document
{
    public class BankStatement : IDocument
    {
        private readonly AccountStatement _statement;

        public BankStatement(AccountStatement accountStatement)
        {
            _statement = accountStatement;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        #region Header

        void ComposeHeader(IContainer container)
        {
            container
                //.Background(Colors.Blue.Lighten5)
                .Padding(15)
                .Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.ConstantItem(120).Element(e =>
                        {
                            var logo = TryLoadLogoBytes();
                            if (logo != null)
                                e.Image(logo);
                        });

                        row.RelativeItem();

                        row.ConstantItem(220).Column(c =>
                        {
                            c.Item().AlignRight()
                                .Text("كشف حساب إلكتروني")
                                .FontSize(18)
                                .Bold();
                                //.FontColor(Colors.LightGreen.Medium);

                            c.Item().AlignRight()
                                .Text($"المده: {_statement.PeriodFrom:d} - {_statement.PeriodTo:d}");

                            c.Item().AlignRight()
                                .Text($"رقم الحساب: {_statement.AccountNumber}")
                                .Bold();
                        });
                    });
                });
        }

        byte[] TryLoadLogoBytes()
        {
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "InputImages", "logo.png");
                if (File.Exists(path))
                    return File.ReadAllBytes(path);
            }
            catch { }
            return null;
        }

        #endregion

        #region Content

        void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(20);

                // Customer Info Card
                col.Item()
                    .Border(1)
                    .BorderColor(Colors.Grey.Lighten2)
                    .Padding(10)
                    .Background(Colors.Grey.Lighten5)
                    .Column(c =>
                    {
                        c.Item().Text(_statement.CustomerName).Bold().FontSize(12);
                        c.Item().Text(_statement.Address);
                    });

                // Summary
                col.Item().Text("Account Summary")
                    .FontSize(13)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                ComposeSummaryBoxes(col.Item());

                // Transactions
                col.Item().PaddingTop(10).AlignRight().Text("تفاصيل التحويلات")
                    .FontSize(13)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                ComposeTransactionsTable(col.Item());
            });
        }

        #endregion

        #region Summary Boxes

        void ComposeSummaryBoxes(IContainer container)
        {
            container.Row(row =>
            {
                SummaryBox(row, "Opening Balance", _statement.OpeningBalance, Colors.Blue.Darken2);
                SummaryBox(row, "Deposits", _statement.TotalDeposits, Colors.Green.Darken2);
                SummaryBox(row, "Withdrawals", _statement.TotalWithdrawals, Colors.Red.Darken2);
                SummaryBox(row, "Closing Balance", _statement.ClosingBalance, Colors.Black, false);
            });
        }

        void SummaryBox(RowDescriptor row, string title, decimal value, string color, bool highlight = false)
        {
            row.RelativeItem()
                .Padding(5)
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Background(highlight ? Colors.Blue.Lighten5 : Colors.White)
                .Padding(10)
                .Column(c =>
                {
                    c.Item().Text(title)
                        .FontSize(9)
                        .FontColor(Colors.Grey.Darken1);

                    c.Item().Text(value.ToString("C"))
                        .Bold()
                        .FontSize(12)
                        .FontColor(color);
                });
        }

        #endregion

        #region Transactions Table

        void ComposeTransactionsTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.ConstantColumn(80);
                    c.RelativeColumn();
                    c.ConstantColumn(90);
                    c.ConstantColumn(90);
                    c.ConstantColumn(90);
                });

                table.Header(h =>
                {
                    HeaderCell(h.Cell(), "Date");
                    HeaderCell(h.Cell(), "Description");
                    HeaderCell(h.Cell(), "Withdrawals", true);
                    HeaderCell(h.Cell(), "Deposits", true);
                    HeaderCell(h.Cell(), "Balance", true);
                });

                bool alternate = false;

                foreach (var t in _statement.Transactions)
                {
                    alternate = !alternate;
                    var bg = alternate ? Colors.Grey.Lighten5 : Colors.White;

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c, t.Date.ToString("dd MMM")));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c, t.Description));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c,
                            t.Withdrawal?.ToString("C") ?? "",
                            true,
                            false,
                            Colors.Red.Darken1));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c,
                            t.Deposite?.ToString("C") ?? "",
                            true,
                            false,
                            Colors.Green.Darken1));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c,
                            t.Balance?.ToString("C") ?? "",
                            true,
                            true));
                }
            });
        }

        #endregion

        #region Footer

        void ComposeFooter(IContainer container)
        {
            container.PaddingTop(10).Row(row =>
            {
                row.RelativeItem()
                    .Text("This statement is system-generated and does not require a signature.")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Darken1);

                row.ConstantItem(100)
                    .AlignRight()
                    .Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
            });
        }

        #endregion

        #region Cell Styles

        void HeaderCell(IContainer container, string text, bool alignRight = false)
        {
            container
                .Background(Colors.Grey.Lighten3)
                .PaddingVertical(7)
                .PaddingHorizontal(6)
                //.BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Element(e =>
                {
                    if (alignRight)
                        e.AlignRight().Text(text).Bold();
                    else
                        e.Text(text).Bold();
                });
        }

        void BodyCell(
            IContainer container,
            string text,
            bool alignRight = false,
            bool bold = false,
            string color = null)
        {
            container
                .PaddingVertical(6)
                .PaddingHorizontal(6)
                //.BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Element(e =>
                {
                    var t = alignRight
                        ? e.AlignRight().Text(text)
                        : e.Text(text);

                    if (bold) t.Bold();
                    if (color != null) t.FontColor(color);
                });
        }

        #endregion
    }
}
