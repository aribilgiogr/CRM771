using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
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

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            throw new NotImplementedException();
        }
    }
}
