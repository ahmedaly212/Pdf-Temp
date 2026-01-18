using DataAccessLayer.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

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
                page.Margin(50);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().AlignCenter().Text("MD Bank – Account Statement");
            });
        }

        void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("MD Bank").FontSize(20).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text("DAY-TO-DAY BANKING").FontSize(12);
                });

                row.ConstantItem(200).Column(col =>
                {
                    col.Item().Text("Statement").Bold();
                    col.Item().Text($"Period: {_statement.PeriodFrom:d} - {_statement.PeriodTo:d}");
                    col.Item().Text($"Account: {_statement.AccountNumber}");
                });
            });
        }

        void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Spacing(25);

                // Customer Info
                col.Item().Text(_statement.CustomerName).Bold();
                col.Item().Text(_statement.Address);

                // Summary
                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn();
                        c.ConstantColumn(120);
                    });

                    table.Cell().PaddingVertical(5).Text("Opening balance");
                    table.Cell().PaddingVertical(5).AlignRight().Text(_statement.OpeningBalance.ToString("C"));

                    table.Cell().PaddingVertical(5).Text("Total deposits");
                    table.Cell().PaddingVertical(5).AlignRight().Text(_statement.TotalDeposits.ToString("C"));

                    table.Cell().PaddingVertical(5).Text("Total withdrawals");
                    table.Cell().PaddingVertical(5).AlignRight().Text(_statement.TotalWithdrawals.ToString("C"));

                    table.Cell().PaddingVertical(5).Text("Closing balance").Bold();
                    table.Cell().PaddingVertical(5).AlignRight().Text(_statement.ClosingBalance.ToString("C")).Bold();
                });

                // Transactions Table
                col.Item().Text("Transaction details").Bold().FontSize(12);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.ConstantColumn(70);
                        c.RelativeColumn();
                        c.ConstantColumn(80);
                        c.ConstantColumn(80);
                        c.ConstantColumn(80);
                    });

                    table.Header(h =>
                    {
                        h.Cell().Text("Date").Bold();
                        h.Cell().Text("Description").Bold();
                        h.Cell().AlignRight().Text("Withdrawals").Bold();
                        h.Cell().AlignRight().Text("Deposits").Bold();
                        h.Cell().AlignRight().Text("Balance").Bold();
                    });

                    foreach (var t in _statement.Transactions)
                    {
                        table.Cell().PaddingVertical(5).Text(t.Date.ToString("MMM dd"));
                        table.Cell().PaddingVertical(5).Text(t.Description);
                        table.Cell().PaddingVertical(5).AlignRight().Text(t.Withdrawal?.ToString("C") ?? "");
                        table.Cell().PaddingVertical(5).AlignRight().Text(t.Deposite?.ToString("C") ?? "");
                        table.Cell().PaddingVertical(5).AlignRight().Text(t.Balance?.ToString("C") ?? "");
                    }
                });
            });
        }
    }
}