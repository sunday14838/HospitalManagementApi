using HospitalManagementApi.Models;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp; // Note: Use MailKit's SmtpClient, NOT System.Net.Mail
using MailKit.Security;
using MimeKit;
using HospitalManagementApi.Services.Interfaces;

namespace HospitalManagementApi.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            // 1. Create a modern MimeMessage
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));
            message.To.Add(MailboxAddress.Parse(to));
            message.Subject = subject;

            // 2. Set body content as HTML
            var bodyBuilder = new BodyBuilder { HtmlBody = body };
            message.Body = bodyBuilder.ToMessageBody();

            // 3. Authenticate and send via MailKit SmtpClient
            using var client = new SmtpClient();

            // StartTls explicitly satisfies Gmail's port 587 encryption requirement
            await client.ConnectAsync(
                _settings.SmtpServer,
                _settings.Port,
                MailKit.Security.SecureSocketOptions.SslOnConnect
            );

            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
