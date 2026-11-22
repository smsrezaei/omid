using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Configuration;
using System.Diagnostics;
using System.Runtime;
using MailKitEmailSender.Config;
using System.Net.Mail;
using System.Net;
using System.Xml.Linq;

namespace MailKitEmailSender
{

    public class EmailService : IEmailService
    {
        //private readonly MailConfig _settings;

        //public EmailService(IOptions<MailConfig> settings)
        //{
        //    _settings = settings.Value;
        //}

        public async Task Send(string to, string subject, string html = null, string from = null)
        {
            //var EmailFrom = _settings.EmailFrom;
            //var SmtpHost = _settings.SmtpHost;
            //var SmtpPort = _settings.SmtpPort;
            //var SmtpUser = _settings.SmtpUser;
            //var SmtpPass = _settings.SmtpPass;


            // gmail
            //smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            // hotmail
            //smtp.Connect("smtp.live.com", 587, SecureSocketOptions.StartTls);
            // office 365
            //smtp.Connect("smtp.office365.com", 587, SecureSocketOptions.StartTls);
            // aws ses (simple email service)
            //smtp.Connect("email-smtp.[AWS REGION].amazonaws.com", 587, SecureSocketOptions.StartTls)
            // create message

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var mailMessage = new MimeMessage();
            mailMessage.From.Add(MailboxAddress.Parse(from ?? "info@hamrah.academy"));
            mailMessage.To.Add(MailboxAddress.Parse(to));

            mailMessage.Subject = subject;
            mailMessage.Body = new TextPart(TextFormat.Html) { Text = html };
            using (var smtpClient = new MailKit.Net.Smtp.SmtpClient())
            {
                smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                smtpClient.Connect("mail.hamrah.academy", 587, false);
                smtpClient.Authenticate("info@hamrah.academy", "d&9e9mM%y?6ziD'");
                smtpClient.Send(mailMessage);
                smtpClient.Disconnect(true);

            }

        }
    }
}
