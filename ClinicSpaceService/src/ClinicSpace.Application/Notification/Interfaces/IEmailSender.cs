using ClinicSpace.Application.Notification.DTO;

namespace ClinicSpace.Application.Notification.Interfaces;
public interface IEmailSender
{
    Task SendEmailAsync(EmailMessage emailMessage, CancellationToken cancellationToken);
}