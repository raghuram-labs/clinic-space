using System.Net;
using System.Text.Json;
using ClinicSpace.Application.Exceptions;
// using Microsoft.AspNetCore.Mvc;

namespace ClinicSpace.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "An exception occurred while processing the request.");

            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

            var (statusCode, message) = exception switch
        {
            ResourceNotFoundException =>
                (HttpStatusCode.NotFound, exception.Message),

            AuthenticationFailedException =>
                (HttpStatusCode.Unauthorized, exception.Message),

            // BusinessException =>
            //     (HttpStatusCode.BadRequest, exception.Message),

            ArgumentException =>
                (HttpStatusCode.BadRequest, exception.Message),

            _ =>
                (HttpStatusCode.InternalServerError,
                 "An unexpected error occurred. Please try again later.")
        };

            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                Type =  (int)statusCode,
                Title = statusCode.ToString(),
                Status = (int)statusCode,
                Detail = message,
                TraceId = context.TraceIdentifier
            };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
        }
}
