using ClinicSpace.Application.Notification.DTO;

namespace ClinicSpace.Application.Notification.Interfaces;

public interface IEmailStatusService
{
    Task<EmailCaptureStatus?> GetStatusAsync(
        Guid messageId,
        CancellationToken cancellationToken = default);    
}