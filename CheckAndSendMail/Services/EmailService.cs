using CheckAndSendMail.Services.Interface;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Text;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using MimeKit;
using MailKit;

namespace CheckAndSendMail.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<bool> CheckNewMail(string searchSubject)
        {
            try 
            {
                var mail = _config["Email:SenderAddress"];
                var password = _config["Email:AppPassword"];

                var client = new ImapClient();
                // connect to Imap
                await client.ConnectAsync(_config["Email:ImapServer"], 
                    _config.GetValue<int>("Email:ImapPort"),
                    SecureSocketOptions.SslOnConnect);
                // Authenticate
                await client.AuthenticateAsync(mail, password);
                // open mail
                var inbox = client.Inbox;
                await inbox.OpenAsync(FolderAccess.ReadWrite);
                //search for subject
                var query = SearchQuery.NotSeen.And(SearchQuery.SubjectContains(searchSubject));
                var results = await inbox.SearchAsync(query);

                foreach (var unseen in results)
                {
                    // get requester mail 
                    var message = await inbox.GetMessageAsync(unseen);
                    var senderMail = message.From.Mailboxes.FirstOrDefault()?.Address;
                    if (senderMail is null)
                        continue;
                    // send mail to the requester
                    await inbox.AddFlagsAsync(unseen, MessageFlags.Seen, true);
                    var isSent = SendEmailAsync(senderMail, "Reply From Smtp",
                    $"you got this mail {DateTime.Now}");
                }
                
                //disconnect
                await client.DisconnectAsync(true);
                
                return results.Count > 0;
            }
            catch(Exception ex)
            {
                Console.WriteLine("error: " +ex);
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var mail = _config["Email:SenderAddress"];
                var password = _config["Email:AppPassword"];

                var smtpClinet = CreateSmtp();

                var Sendmail = new MailMessage(
                    from: mail,
                    to: to,
                    subject: subject,
                    body: body
                );
                await smtpClinet.SendMailAsync(Sendmail);

                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine("error: "+ex);
                return false;
            }
        }

        private SmtpClient CreateSmtp()
        {
            var mail = _config["Email:SenderAddress"];
            var password = _config["Email:AppPassword"];

            var smtpClinet = new SmtpClient
            {
                Port = _config.GetValue<int>("Email:SmtpPort"),
                EnableSsl = _config.GetValue<bool>("Email:UseSsl"),
                Host = _config["Email:SmtpServer"],
                Credentials = new NetworkCredential(mail, password)
            };

            return smtpClinet;
        }
    }
}
