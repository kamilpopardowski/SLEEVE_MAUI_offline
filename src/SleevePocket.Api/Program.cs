using SleevePocket.Api.Extensions;
using SleevePocket.Contracts.Health;
using SleevePocket.Core.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Shared domain/application services and configuration bindings from SleevePocket.Core.
builder.Services.AddSleevePocketCore(builder.Configuration);

// Development-time CORS policy so the MAUI Blazor Hybrid app (and future web clients) can call
// this API from a different origin while running locally.
builder.Services.AddDevelopmentCors(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors(DevelopmentCorsExtensions.PolicyName);
}

app.UseHttpsRedirection();

app.MapGet("/api/health", () => new HealthCheckResponse(
        Status: "Healthy",
        TimestampUtc: DateTimeOffset.UtcNow,
        Version: typeof(Program).Assembly.GetName().Version?.ToString() ?? "1.0.0"))
    .WithName("GetHealth");

app.Run();

// Exposed for WebApplicationFactory-based integration tests in the future.
public partial class Program;
