using CheckAndSendMail.Document;
using CheckAndSendMail.Services.Interface;
using DataAccessLayer.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace CheckAndSendMail
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IEmailService _emailService;
        private readonly IPdfService _pdfService;

        public Worker(ILogger<Worker> logger, IEmailService emailService, IPdfService pdfService)
        {
            _logger = logger;
            _emailService = emailService;
            _pdfService = pdfService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // create temporary account statement
                    var statement = CreateTempStatement();

                    // generate PDF
                    var pdfBytes = _pdfService.CreatePdf(statement);

                    // save to output file
                    var outputDir = @"D:\Project\TestMail\CheckAndSendMail\CheckAndSendMail\OutputStatement";
                    if (!Directory.Exists(outputDir))
                    {
                        Directory.CreateDirectory(outputDir);
                    }
                    var path = Path.Combine(outputDir, $"statement_{Guid.NewGuid():N}.pdf");
                    await File.WriteAllBytesAsync(path, pdfBytes, stoppingToken);

                    _logger.LogInformation("Generated statement at {Path}", path);

                    // check new mail as before
                    //await _emailService.CheckNewMail("Test Mail from ahmed aly");

                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while generating statement or checking mail");
                }

                await Task.Delay(1000, stoppingToken);
            }
        }

        private AccountStatement CreateTempStatement()
        {
            var now = DateTime.Now;
            var transactions = new List<Transaction>
            {
                new Transaction { Date = now.AddDays(-10), Description = "Opening balance", Balance = 1000m },
                new Transaction { Date = now.AddDays(-5), Description = "Salary", Deposite = 2000m, Balance = 3000m },
                new Transaction { Date = now.AddDays(-2), Description = "Rent", Withdrawal = 800m, Balance = 2200m }
            };

            var opening = 1000m;
            var totalDeposits = 2000m;
            var totalWithdrawals = 800m;
            var closing = opening + totalDeposits - totalWithdrawals;

            return new AccountStatement
            {
                AccountNumber = "123456789",
                CustomerName = "John Doe",
                Address = "123 Main St, City",
                PeriodFrom = now.AddDays(-30),
                PeriodTo = now,
                OpeningBalance = opening,
                TotalDeposits = totalDeposits,
                TotalWithdrawals = totalWithdrawals,
                ClosingBalance = closing,
                Transactions = transactions
            };
        }
    }
}
