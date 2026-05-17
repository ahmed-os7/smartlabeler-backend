using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using SmartLabeler.Core.Service.Abstraction.Interfaces;
using SmartLabeler.Shared.DTOs.Auth;

namespace SmartLabeler.Core.Service.Implementations;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> emailSettings, ILogger<EmailService> logger)
    {
        _emailSettings = emailSettings.Value;
        _logger = logger;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_emailSettings.DisplayName, _emailSettings.From));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = body, TextBody = body };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            
            // Connect
            await smtp.ConnectAsync(_emailSettings.Host, _emailSettings.Port, 
                _emailSettings.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None);
            
            // Authenticate if needed
            if (!string.IsNullOrEmpty(_emailSettings.UserName) && !string.IsNullOrEmpty(_emailSettings.Password))
            {
                await smtp.AuthenticateAsync(_emailSettings.UserName, _emailSettings.Password);
            }

            // Send
            await smtp.SendAsync(email);
            
            // Disconnect
            await smtp.DisconnectAsync(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            throw; // Re-throw or handle accordingly based on requirements
        }
    }
}
