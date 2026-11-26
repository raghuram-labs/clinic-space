using ClinicSpace.Infrastructure.Persistence;
using ClinicSpace.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ClinicSpace.Infrastructure.Repositories;

namespace ClinicSpace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ClinicSpaceDB");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The PostgreSQL connection string 'ConnectionStrings:ClinicSpaceDB' is required.");
        }

        services.AddDbContext<ClinicSpaceDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<ISpaceRequestRepository, SpaceRequestRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        return services;
    }
}
