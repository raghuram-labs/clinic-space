namespace ClinicSpace.Infrastructure.Notification.Email;
public class EmailSettings
{
    public string Host { get; set; } = "localhost";

    public int Port { get; set; } = 2525;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string FromEmail { get; set; } = string.Empty;

    public string FromName { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = false;
}