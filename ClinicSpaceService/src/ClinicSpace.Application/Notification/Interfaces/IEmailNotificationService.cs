namespace ClinicSpace.Application.Notification.Interfaces;
public interface IEmailNotificationService
{
    Task SendEmailNotificationAsync(string recipients, string sender, string subject, string body, CancellationToken cancellationToken);
}