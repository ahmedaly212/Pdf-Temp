using System;
using System.Collections.Generic;
using System.Text;

namespace CheckAndSendMail.Services.Interface
{
    public interface IEmailService
    {
        Task<bool> CheckNewMail(string subject);
        Task<bool> SendEmailAsync(string to, string subject, string body);
    }
}
