namespace ClinicSpace.Application.Notification.Interfaces;
public interface IEmailNotificationService
{
    Task<string> SendEmailNotificationAsync(string to, string from, string subject, string body, CancellationToken cancellationToken);
}