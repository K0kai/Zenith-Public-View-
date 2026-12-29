using ArcherSolutionsServer.Connection;
using ArcherSolutionsServer.Connection.Discord;
using ArcherSolutionsServer.Connection.Endpoints;
using ArcherSolutionsServer.Connection.Sessions;
using ArcherSolutionsServer.Connection.SignalR;
using ArcherSolutionsServer.DirectoriesControl;
using ArcherSolutionsServer.Workspace.Powerhouse;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    // Certificate path and password come from the environment, never from source code.
    var certPath = Environment.GetEnvironmentVariable("ARCHER_CERT_PATH");
    var certPassword = Environment.GetEnvironmentVariable("ARCHER_CERT_PASSWORD");
    if (!string.IsNullOrWhiteSpace(certPath) && File.Exists(certPath))
    {
        options.ListenAnyIP(5001, listenOptions =>
        {
            listenOptions.UseHttps(certPath, certPassword);
        });
    }
    else
    {
        Console.WriteLine("ARCHER_CERT_PATH not set or not found: HTTPS listener on 5001 disabled.");
    }
    options.ListenAnyIP(5000);
});

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("UserCooldown", context =>
    {
        // Limit per session (can use IP or header)
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: key => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,                 // max 5 requests
                Window = TimeSpan.FromSeconds(10), // per 10 seconds
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0 // no queue
            });
    });

    options.AddPolicy("ReportCooldown", context =>
    {
        // Limit per session (can use IP or header)
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.User.Identity?.Name ?? context.Connection.RemoteIpAddress?.ToString() ?? "anonymous",
            factory: key => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 1,                 // max 1 requests
                Window = TimeSpan.FromSeconds(30), // per 30 seconds
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0, // no queue
            });
    });
});

builder.Services.AddSingleton<IUserIdProvider, SessionTokenUserIdProvider>();

builder.Services.AddSignalR().AddHubOptions<ZenithHub>(options =>
{
    options.EnableDetailedErrors = true;
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    options.KeepAliveInterval = TimeSpan.FromSeconds(10);
}).AddNewtonsoftJsonProtocol();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50_000_000;
});



var app = builder.Build();

#if DEBUG

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next();
});

app.Use(async (context, next) =>
{
    await next();
    if (context.Response.StatusCode == 400)
    {
        Console.WriteLine("Bad Request: model binding likely failed");
    }
});

#endif

ContainerManager.Instance.InitializeTest();

app.MapHub<ZenithHub>("/zenith-socket");

app.UseRateLimiter();

Bot.InitializeBot();

app.MapScoutEndpoints();

app.MapGeneralEndpoints();

app.MapArcherEndpoints();

app.MapZenithEndpoints();

GeneralAuthenticationEndpoints.InitializeHeartbeatCache();

app.MapGeneralAuthenticationEndpoints();



_ = SessionManager.Instance;
_ = ServerProperties.Instance;

#if DEBUG
app.MapGet("/", () => "Hello World!");
#endif

FolderControl.EnsureDirectoriesExist();

app.Run();
