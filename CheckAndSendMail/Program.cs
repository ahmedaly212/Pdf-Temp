using CheckAndSendMail;
using CheckAndSendMail.Services;
using CheckAndSendMail.Services.Interface;
using QuestPDF.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

// Configure QuestPDF license (Community license is free for organizations with < $1M annual revenue)
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddSingleton<IPdfService, PdfService>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();