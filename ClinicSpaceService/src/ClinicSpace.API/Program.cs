using Scalar.AspNetCore;
using NSwag.AspNetCore;
using ClinicSpace.Application;
using ClinicSpace.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseSwaggerUi(settings =>
    {
        settings.Path = "/swagger";
        settings.DocumentTitle = "ClinicSpace API";
        settings.SwaggerRoutes.Add(new SwaggerUiRoute("v1", "/openapi/v1.json"));
    });
}

app.UseHsts();
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
