using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using Utils.Models;

namespace Utils.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly SmtpOptions options;

        public EmailSender(IOptions<SmtpOptions> options)
        {
            this.options = options.Value;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            try
            {
                using var message = new MailMessage();
                message.From = new MailAddress(options.SenderEmail, options.SenderName, Encoding.UTF8);
                message.To.Add(new MailAddress(email));
                message.Subject = subject;
                message.SubjectEncoding = Encoding.UTF8;
                message.Body = htmlMessage;
                message.BodyEncoding = Encoding.UTF8;
                message.IsBodyHtml = true;

                using var client = new SmtpClient(options.Host, options.Port);
                client.EnableSsl = options.EnableSSL;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;

                if (!string.IsNullOrEmpty(options.UserName) && !string.IsNullOrEmpty(options.Password))
                {
                    client.Credentials = new System.Net.NetworkCredential(options.UserName, options.Password);
                }

                await client.SendMailAsync(message);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
