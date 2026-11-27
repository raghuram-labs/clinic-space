using ClinicSpace.Application.Interfaces;
using ClinicSpace.Application.Notification.Interfaces;
using ClinicSpace.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicSpace.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ISpaceRequestService, SpaceRequestService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IEmailNotificationService, EmailNotificationService>();
        return services;
    }
}
