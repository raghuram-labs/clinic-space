using ClinicSpace.Application.Notification.DTO;
using ClinicSpace.Application.Notification.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MailKit;
using MimeKit;

namespace ClinicSpace.Infrastructure.Notification.Email;

public class SmtpEmailSender : IEmailSender
{
    private readonly EmailSettings _emailSettings;

    public SmtpEmailSender(IOptions<EmailSettings> options)
    {
        _emailSettings=options.Value;
    }
    public async Task SendEmailAsync(EmailMessage emailMessage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(emailMessage);
        cancellationToken.ThrowIfCancellationRequested();

        var bodyBuilder =new BodyBuilder();
        bodyBuilder.TextBody=emailMessage.Body;

        var message = new MimeMessage();
        
        message.From.Add(
            new MailboxAddress(
                _emailSettings.FromName,
                emailMessage.Sender));
        
        message.To.Add(MailboxAddress.Parse(emailMessage.Recipients));

        message.Subject=emailMessage.Subject;
               
        message.Body=bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();

        try
        {
            var securityOption = _emailSettings.EnableSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.None;

            await client.ConnectAsync(
                _emailSettings.Host,
                _emailSettings.Port,
                securityOption,
                cancellationToken);

            // Authenticate only when credentials are configured.
            if (!string.IsNullOrWhiteSpace(_emailSettings.Username))
            {
                await client.AuthenticateAsync(
                    _emailSettings.Username,
                    _emailSettings.Password,
                    cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(
                    true,
                    CancellationToken.None);
            }
        }

        // return emailContent;
    }
    
}