// Program.cs
using CheckAndSendMail;
using CheckAndSendMail.Services;
using CheckAndSendMail.Services.Interface;
using QuestPDF;
using QuestPDF.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// Set QuestPDF license once at startup
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddSingleton<IPdfService, PdfService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();