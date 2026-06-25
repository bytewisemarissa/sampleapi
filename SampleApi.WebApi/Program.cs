using Microsoft.Extensions.Options;
using Serilog;
using SampleApi.Library;
using SampleApi.WebApi.Configuration;
using SampleApi.WebApi.Middleware;

var logFile = Path.Combine("logs", "sampleapi.log");
if (File.Exists(logFile))
    File.Delete(logFile);

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: false)
    .AddJsonFile("serilog.json", optional: false, reloadOnChange: false);

builder.Host.UseSerilog((context, services, config) =>
    config
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

builder.Services.Configure<AuthenticationOptions>(builder.Configuration.GetSection("Authentication"));

builder.Services.AddScoped<RequestLoggingMiddleware>();
builder.Services.AddScoped<AuthenticationMiddleware>();

builder.Services.Scan(scan => scan
    .FromAssemblyOf<Program>()
    .AddClasses(classes => classes.InNamespaces("SampleApi.WebApi.Services"))
    .AsImplementedInterfaces()
    .WithScopedLifetime());

builder.Services.AddSampleApiLibrary();
//builder.Services.AddWeirdSampleApiLibrary();
builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddOpenApi();

var app = builder.Build();

var logger = app.Logger;

logger.LogInformation("Starting SampleApi in {Environment} environment", app.Environment.EnvironmentName);

var authOptions = app.Services.GetRequiredService<IOptions<AuthenticationOptions>>().Value;
if (authOptions.ApiKeys.Length == 0)
    logger.LogWarning("No API keys configured — all authenticated endpoints will reject requests");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    logger.LogInformation("OpenAPI endpoint enabled at /openapi/v1.json");
}

app.UseRouting();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.MapControllers();

logger.LogInformation("SampleApi startup complete");

app.Run();
