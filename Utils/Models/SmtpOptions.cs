using System;
using System.Collections.Generic;
using System.Text;

namespace Utils.Models
{
    public class SmtpOptions
    {
        public const string SECTION_NAME = "SmtpOptions";

        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587; // Global güvenli port
        public bool EnableSSL { get; set; } = true; // Güvenli bağlantı için SSL
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
    }
}
