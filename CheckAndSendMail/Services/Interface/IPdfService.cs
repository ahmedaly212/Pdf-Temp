using CheckAndSendMail.Document;
using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheckAndSendMail.Services.Interface
{
    public interface IPdfService
    {
        byte[] CreatePdf(AccountStatement statement);
    }
}
