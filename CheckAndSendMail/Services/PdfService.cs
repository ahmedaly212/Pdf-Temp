using CheckAndSendMail.Document;
using CheckAndSendMail.Services.Interface;
using DataAccessLayer.Models;
using QuestPDF.Fluent;
using System;
using System.IO;

namespace CheckAndSendMail.Services
{
    public class PdfService : IPdfService
    {
        public byte[] CreatePdf(AccountStatement statement)
        {
            // Generate PDF using QuestPDF
            var document = new BankStatement(statement);
            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            var pdfBytes = stream.ToArray();
            
            // Also save HTML output for debugging
            string htmlOutput = GenerateHtmlDebug(statement);
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "OutputStatement");
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
            
            string htmlPath = Path.Combine(outputDir, $"statement_{Guid.NewGuid()}.html");
            File.WriteAllText(htmlPath, htmlOutput);
            Console.WriteLine($"HTML output saved to: {htmlPath}");
            
            return pdfBytes;
        }

        private string GenerateHtmlDebug(AccountStatement s)
        {
            // Load logo as data URI if present
            string logoImg = "";
            try
            {
                string[] logoCandidates = new[]
                {
                    Path.Combine(Directory.GetCurrentDirectory(), "InputImages", "logo.png"),
                    Path.Combine(AppContext.BaseDirectory, "InputImages", "logo.png")
                };

                foreach (var logoPath in logoCandidates)
                {
                    if (File.Exists(logoPath))
                    {
                        var bytes = File.ReadAllBytes(logoPath);
                        var base64 = Convert.ToBase64String(bytes);
                        logoImg = $"<img src='data:image/png;base64,{base64}' style='max-height:60px;'/>";
                        break;
                    }
                }
            }
            catch { }

            var txRows = "";
            foreach (var t in s.Transactions)
            {
                txRows += $@"
                <tr>
                    <td style='padding:8px;border-bottom:1px solid #eee;'>{t.Date:dd MMM}</td>
                    <td style='padding:8px;border-bottom:1px solid #eee;'>{t.Description}</td>
                    <td style='padding:8px;border-bottom:1px solid #eee;text-align:right;'>{(t.Withdrawal?.ToString("C") ?? "")}</td>
                    <td style='padding:8px;border-bottom:1px solid #eee;text-align:right;'>{(t.Deposite?.ToString("C") ?? "")}</td>
                    <td style='padding:8px;border-bottom:1px solid #eee;text-align:right;font-weight:bold;'>{(t.Balance?.ToString("C") ?? "")}</td>
                </tr>";
            }

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <style>
        body {{ font-family: Arial, sans-serif; color: #333; margin: 0; padding: 10px; }}
        .header {{ display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #1e67b8; padding-bottom: 10px; margin-bottom: 15px; }}
        .brand {{ display: flex; align-items: center; gap: 12px; }}
        .brand .text {{ }}
        .title {{ font-size: 18px; font-weight: bold; color: #1e67b8; margin: 0; }}
        .subtitle {{ font-size: 12px; color: #666; margin: 0; }}
        .statement-info {{ text-align: right; font-size: 11px; line-height: 1.6; }}
        .customer {{ margin: 12px 0; }}
        .customer-name {{ font-weight: bold; font-size: 12px; }}
        .section-title {{ font-size: 13px; font-weight: bold; color: #1e67b8; margin-top: 15px; margin-bottom: 8px; }}
        .summary {{ border: 1px solid #ddd; border-radius: 4px; overflow: hidden; margin-bottom: 15px; }}
        .summary-row {{ display: flex; padding: 10px; border-bottom: 1px solid #eee; }}
        .summary-row:last-child {{ border-bottom: none; }}
        .summary-row:nth-child(odd) {{ background: #fafafa; }}
        .summary-row:nth-child(4) {{ background: #eaf3ff; font-weight: bold; }}
        .summary-label {{ flex: 1; }}
        .summary-value {{ width: 140px; text-align: right; }}
        table {{ width: 100%; border-collapse: collapse; font-size: 11px; }}
        th {{ background: #1e67b8; color: white; padding: 10px; text-align: left; font-weight: bold; }}
        th.right {{ text-align: right; }}
    </style>
</head>
<body>
    <div class='header'>
        <div class='brand'>
            {logoImg}
            <div class='text'>
                <div class='title'>MD Bank</div>
                <div class='subtitle'>Day-to-day banking</div>
            </div>
        </div>
        <div class='statement-info'>
            <div style='font-weight:bold;'>Account Statement</div>
            <div>Period: {s.PeriodFrom:d} - {s.PeriodTo:d}</div>
            <div>Account: {s.AccountNumber}</div>
        </div>
    </div>

    <div class='customer'>
        <div class='customer-name'>{s.CustomerName}</div>
        <div>{s.Address}</div>
    </div>

    <div class='section-title'>Account Summary</div>
    <div class='summary'>
        <div class='summary-row'>
            <div class='summary-label'>Opening Balance</div>
            <div class='summary-value'>{s.OpeningBalance:C}</div>
        </div>
        <div class='summary-row'>
            <div class='summary-label'>Total Deposits</div>
            <div class='summary-value'>{s.TotalDeposits:C}</div>
        </div>
        <div class='summary-row'>
            <div class='summary-label'>Total Withdrawals</div>
            <div class='summary-value'>{s.TotalWithdrawals:C}</div>
        </div>
        <div class='summary-row'>
            <div class='summary-label'>Closing Balance</div>
            <div class='summary-value'>{s.ClosingBalance:C}</div>
        </div>
    </div>

    <div class='section-title'>Transaction Details</div>
    <table>
        <thead>
            <tr>
                <th>Date</th>
                <th>Description</th>
                <th class='right'>Withdrawals</th>
                <th class='right'>Deposits</th>
                <th class='right'>Balance</th>
            </tr>
        </thead>
        <tbody>
            {txRows}
        </tbody>
    </table>
</body>
</html>";
        }
    }
}
