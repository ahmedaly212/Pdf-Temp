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
                page.Footer().AlignCenter().Text("MD Bank – Account Statement");
            });
        }

        #region Header

        void ComposeHeader(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.ConstantItem(120).AlignMiddle().Element(e =>
                    {
                        var logo = TryLoadLogoBytes();
                        if (logo != null)
                            e.Image(logo);
                        else
                            e.Image(Placeholders.Image(120, 60));
                    });

                    row.RelativeItem().AlignMiddle().Text("MD BANK")
                        .FontSize(20)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    row.ConstantItem(220).AlignMiddle().Column(c =>
                    {
                        c.Item().AlignRight().Text("ACCOUNT STATEMENT").Bold();
                        c.Item().AlignRight().Text($"Period: {_statement.PeriodFrom:d} - {_statement.PeriodTo:d}");
                        c.Item().AlignRight().Text($"Account: {_statement.AccountNumber}");
                    });
                });

                col.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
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

                // Customer Info
                col.Item().Text(_statement.CustomerName).Bold().FontSize(12);
                col.Item().Text(_statement.Address);

                // Summary Title
                col.Item().PaddingTop(10).Text("Account Summary")
                    .FontSize(13)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                ComposeSummaryTable(col.Item());

                // Transactions Title
                col.Item().PaddingTop(15).Text("Transaction Details")
                    .FontSize(13)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                ComposeTransactionsTable(col.Item());
            });
        }

        #endregion

        #region Summary Table

        void ComposeSummaryTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(c =>
                {
                    c.RelativeColumn();
                    c.ConstantColumn(140);
                });

                SummaryRow(table, "Opening Balance", _statement.OpeningBalance);
                SummaryRow(table, "Total Deposits", _statement.TotalDeposits);
                SummaryRow(table, "Total Withdrawals", _statement.TotalWithdrawals);
                SummaryRow(table, "Closing Balance", _statement.ClosingBalance, true);
            });
        }

        void SummaryRow(TableDescriptor table, string label, decimal value, bool bold = false)
        {
            BodyCell(table.Cell(), label, bold: bold);
            BodyCell(table.Cell(), value.ToString("C"), alignRight: true, bold: bold);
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

                // Header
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
                        BodyCell(c, t.Withdrawal?.ToString("C") ?? "", true));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c, t.Deposite?.ToString("C") ?? "", true));

                    table.Cell().Background(bg).Element(c =>
                        BodyCell(c, t.Balance?.ToString("C") ?? "", true));
                }
            });
        }

        #endregion

        #region Cell Styles

        void HeaderCell(IContainer container, string text, bool alignRight = false)
        {
            container
                .Background(Colors.Grey.Lighten3)
                .PaddingVertical(6)
                .PaddingHorizontal(5)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Element(e =>
                {
                    if (alignRight)
                        e.AlignRight().Text(text).Bold();
                    else
                        e.Text(text).Bold();
                });
        }


        void BodyCell(IContainer container, string text, bool alignRight = false, bool bold = false)
        {
            container
                .PaddingVertical(6)
                .PaddingHorizontal(5)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Element(e =>
                {
                    if (alignRight)
                    {
                        var t = e.AlignRight().Text(text);
                        if (bold) t.Bold();
                    }
                    else
                    {
                        var t = e.Text(text);
                        if (bold) t.Bold();
                    }
                });
        }


        #endregion
    }
}
