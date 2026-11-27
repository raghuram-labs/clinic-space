namespace ClinicSpace.Application.Notification.DTO;

public class EmailMessage
{
    public string Recipients { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Sender { get; set; } = string.Empty;
}