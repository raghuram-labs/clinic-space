using ClinicSpace.Application.Notification.DTO;
using ClinicSpace.Application.Notification.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Controllers;

[ApiController]
[Route("api/v1/notification")]
public class NotificationsController: ControllerBase
{
    private readonly IEmailNotificationService _emailService;

    public NotificationsController(IEmailNotificationService emailService)
    {
        _emailService=emailService;
    }

    [HttpPost("email")]
    public async Task<IActionResult> SendEmail(
        [FromBody] EmailMessage request,
        CancellationToken cancellationToken)
    {
        await _emailService.SendEmailNotificationAsync(
            request.Recipients,
            request.Sender,
            request.Subject,
            request.Body,
            cancellationToken);

        return Ok(new
        {
            Success = true,
            Message = "Email notification sent successfully."
        });
    }
    
}