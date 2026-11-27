using ClinicSpace.Application.Notification.DTO;
using ClinicSpace.Application.Notification.Interfaces;

namespace ClinicSpace.Infrastructure.Notification.Email;

public class SmtpEmailSender : IEmailSender
{
    public async Task<string> SendEmailAsync(EmailMessage emailMessage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(emailMessage);
        cancellationToken.ThrowIfCancellationRequested();

        var emailContent = $"From: {emailMessage.From}{Environment.NewLine}" +
            $"To: {emailMessage.To}{Environment.NewLine}" +
            $"Subject: {emailMessage.Subject}{Environment.NewLine}" +
            Environment.NewLine +
            emailMessage.Body;

        return emailContent;
    }
    
}