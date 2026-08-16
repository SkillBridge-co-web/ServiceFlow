using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using ServiceFlow.Business.Services.Interfaces;
using ServiceFlow.Web.Settings;

namespace ServiceFlow.Web.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<EmailSettings> settings,
            ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                throw new ArgumentException(
                    "Recipient email is required.",
                    nameof(toEmail));
            }

            MimeMessage message = new();

            message.From.Add(
                MailboxAddress.Parse(
                    _settings.SenderEmail));

            message.To.Add(
                MailboxAddress.Parse(
                    toEmail));

            message.Subject = subject;

            message.Body =
                new BodyBuilder
                {
                    HtmlBody = htmlBody
                }
                .ToMessageBody();

            using SmtpClient client = new();

            try
            {
                await client.ConnectAsync(
                    _settings.SmtpServer,
                    _settings.SmtpPort,
                    SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(
                    _settings.SenderEmail,
                    _settings.SenderPassword);

                await client.SendAsync(message);

                await client.DisconnectAsync(true);

                _logger.LogInformation(
                    "Email sent successfully to {Recipient} with subject {Subject}.",
                    toEmail,
                    subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send email to {Recipient}.",
                    toEmail);

                throw;
            }
        }
    }
}