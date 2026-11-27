namespace ClinicSpace.Application.Notification.DTO;

public class EmailCaptureStatus
{
    public Guid MessageId { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? Subject { get; set; }

    public string? From { get; set; }

    public string Recipients { get; set; }

    public DateTimeOffset? ReceivedDate { get; set; }

    public string Message { get; set; } = string.Empty;
}