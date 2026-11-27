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

    public async Task SendEmailNotificationAsync(string recipients, string sender, string subject, string body, CancellationToken cancellationToken)
    {
        var emailMessage = new EmailMessage
        {
            Recipients = recipients,
            Subject = subject,
            Body = body,
            Sender = sender
        };

        await _emailSender.SendEmailAsync(emailMessage, cancellationToken);
    }
}
