using CheckAndSendMail.Document;
using CheckAndSendMail.Services.Interface;
using DataAccessLayer.Models;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheckAndSendMail.Services
{
    public class PdfService : IPdfService
    {

        public byte[] CreatePdf(AccountStatement statement)
        {
            var doucument = new BankStatement(statement);
            using var stream = new MemoryStream();
            doucument.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}
