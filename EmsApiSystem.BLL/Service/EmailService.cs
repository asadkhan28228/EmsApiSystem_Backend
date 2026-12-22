
using EmsApiSystem.BLL.Interfaces;
using EmsApiSystem.BLL.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace EmsApiSystem.BLL.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;

            Console.WriteLine("========== SMTP DEBUG ==========");
            Console.WriteLine($"Server: {_emailSettings.SmtpServer}");
            Console.WriteLine($"Port: {_emailSettings.Port}");
            Console.WriteLine($"Username: {_emailSettings.Username}");
            Console.WriteLine($"Sender: {_emailSettings.SenderEmail}");
            Console.WriteLine($"Password Length: {_emailSettings.Password?.Length ?? 0}");
            Console.WriteLine("================================");
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(_emailSettings.Username) ||
                string.IsNullOrWhiteSpace(_emailSettings.Password))
            {
                throw new InvalidOperationException(
                    "Email username or password is missing.");
            }

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _emailSettings.SenderName,
                _emailSettings.SenderEmail));

            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };

            email.Body = bodyBuilder.ToMessageBody();

            using var smtpClient = new SmtpClient();

            await smtpClient.ConnectAsync(
                _emailSettings.SmtpServer.Trim(),
                _emailSettings.Port,
                SecureSocketOptions.StartTls);

            await smtpClient.AuthenticateAsync(
                _emailSettings.Username.Trim(),
                _emailSettings.Password.Trim());

            await smtpClient.SendAsync(email);

            await smtpClient.DisconnectAsync(true);
        }
    }
}
