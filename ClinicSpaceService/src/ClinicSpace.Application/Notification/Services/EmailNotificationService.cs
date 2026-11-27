using ClinicSpace.Application.Notification.DTO;
using ClinicSpace.Application.Notification.Interfaces;

namespace ClinicSpace.Application.Services;
public class EmailNotificationService : IEmailNotificationService
{
    private readonly IEmailSender _emailSender;

    public EmailNotificationService(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }

    public async Task<string> SendEmailNotificationAsync(string to, string from, string subject, string body, CancellationToken cancellationToken)
    {
        var emailMessage = new EmailMessage
        {
            To = to,
            Subject = subject,
            Body = body,
            From = from
        };

        return await _emailSender.SendEmailAsync(emailMessage, cancellationToken);
    }
}
