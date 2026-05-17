namespace SmartLabeler.Core.Service.Abstraction.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
}
