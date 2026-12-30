using FlagFlow.API.Extensions;
using FlagFlow.API.Middleware;
using FlagFlow.API.Services;
using FlagFlow.API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Framework services
builder.Services.AddControllers();

builder.Services.AddOpenApi();

// Database
builder.Services.AddDatabaseServices(
    builder.Configuration);

// Exception handling
builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

builder.Services.AddProblemDetails();

// Application services
builder.Services.AddScoped<
    IFeatureFlagService,
    FeatureFlagService>();

builder.Services.AddScoped<
    IFeatureConfigurationService,
    FeatureConfigurationService>();

builder.Services.AddScoped<
    IEnvironmentService,
    EnvironmentService>();

var app = builder.Build();

// Centralized exception handling
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();