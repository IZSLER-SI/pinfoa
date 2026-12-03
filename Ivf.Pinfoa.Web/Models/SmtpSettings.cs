using MailKit.Security;

namespace Ivf.Pinfoa.Web.Models
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public SecureSocketOptions SecureSocketOptions { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
    }
}
