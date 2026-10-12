using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Common
{
    public class EmailSender : IEmailSender

    {
        private readonly IConfiguration _configuration;

        EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public Task SendEmailAsync(string email, string subject, string message)
        {
            var fromEmail = _configuration["EmailSettings:Email"];
            if (string.IsNullOrWhiteSpace(fromEmail))
                throw new InvalidOperationException("Sender email address is not configured.");
            var host = _configuration["EmailSettings:Host"];
            var portString = _configuration["EmailSettings:Port"];
            if (string.IsNullOrWhiteSpace(host))
                throw new InvalidOperationException("SMTP host is not configured.");
            if (string.IsNullOrWhiteSpace(portString))
                throw new InvalidOperationException("SMTP port is not configured.");

            var client = new SmtpClient(host, int.Parse(portString))
            {
                
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_configuration["EmailSettings:Email"],  _configuration["EmailSettings:Password"])
            };
            return client.SendMailAsync(
          new MailMessage(from: fromEmail,

                          to: email,
                          subject,
                          message
                          )
          {
              IsBodyHtml = true
          }
          );
        }

    }
}
