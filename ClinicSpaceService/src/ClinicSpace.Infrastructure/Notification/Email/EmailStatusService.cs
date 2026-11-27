using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ClinicSpace.Application.Notification.DTO;
using ClinicSpace.Application.Notification.Interfaces;
using Microsoft.Extensions.Logging;

namespace ClinicSpace.Infrastructure.Notification.Email;

public class EmailStatusService: IEmailStatusService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmailStatusService> _logger;

    public EmailStatusService(HttpClient httpClient,ILogger<EmailStatusService> logger)
    {
        _httpClient=httpClient;
        _logger=logger;
    }

    public async Task<EmailCaptureStatus?> GetStatusAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        var url = $"api/messages/{messageId}";

        try
        {
            var response = await _httpClient.GetAsync(
                url,
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            var message = await response.Content
                .ReadFromJsonAsync<JsonElement>(
                    cancellationToken: cancellationToken);

            var receivedDate = message.TryGetProperty(
                "receivedDate", out var dateElement)
                && dateElement.ValueKind == JsonValueKind.String
                    ? dateElement.GetDateTimeOffset()
                    : (DateTimeOffset?)null;

            var recipients = message.TryGetProperty(
                "to", out var toElement)
                && toElement.ValueKind == JsonValueKind.Array
                    ? toElement.EnumerateArray()
                        .Where(x => x.ValueKind == JsonValueKind.String)
                        .Select(x => x.GetString()!)
                        .ToArray()
                    : [];

            return new EmailCaptureStatus
            {
                MessageId = messageId,
                Status = "Captured",
                Subject = GetString(message, "subject"),
                From = GetString(message, "from"),
                Recipients = GetString(message, "recipients"),
                ReceivedDate = receivedDate,
                Message = "Email successfully captured by smtp4dev."
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Unable to retrieve email status from smtp4dev. MessageId: {MessageId}",
                messageId);

            throw;
        }
    }

    private static string? GetString(
        JsonElement element,
        string propertyName)
    {
        return element.TryGetProperty(propertyName, out var property)
            && property.ValueKind == JsonValueKind.String
                ? property.GetString()
                : null;
    }

}