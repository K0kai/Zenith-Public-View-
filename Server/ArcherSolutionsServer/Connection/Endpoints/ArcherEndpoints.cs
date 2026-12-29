using ArcherSolutionsServer.DirectoriesControl;
using Microsoft.Extensions.Caching.Memory;
using System.IO.Compression;

namespace ArcherSolutionsServer.Connection.Endpoints
{
    public static class ArcherEndpoints
    {
        public static MemoryCache UserDownloadCache = new MemoryCache(new MemoryCacheOptions() { SizeLimit = 512, ExpirationScanFrequency = TimeSpan.FromSeconds(10) });
        public static void MapArcherEndpoints(this WebApplication app)
        {

            app.MapGet("archer/download-files", (HttpContext context, string? date) =>
            {
                try
                {
                    var identifierIp = context.Connection.RemoteIpAddress;

                    if (identifierIp == null)
                        return Results.BadRequest("Ip cannot be null");

                    // Only accept a real date (yyyy-MM-dd). Anything else, like "..\\..\\", could point outside the reports folder.
                    if (string.IsNullOrWhiteSpace(date) || !DateOnly.TryParseExact(date, "yyyy-MM-dd", out _))
                        return Results.BadRequest("Invalid date format, expected yyyy-MM-dd");

                    // Cache per IP and date, so a second request for another day doesn't get the previous zip.
                    var cacheKey = $"{identifierIp}|{date}";

                    if (UserDownloadCache.TryGetValue(cacheKey, out MemoryStream? cachedStream))
                    {
                        if (cachedStream != null)
                        {
                            cachedStream.Position = 0;
                            // Set Content-Disposition header to force download as .zip
                            context.Response.Headers.ContentDisposition = $"attachment; filename=\"reports_{date}.zip\"";
                            return Results.File(cachedStream.ToArray(), "application/zip");
                        }
                    }

                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Reports requested by: {identifierIp}");

                    if (string.IsNullOrWhiteSpace(date))
                    {
                        Console.WriteLine($"[{ServerProperties.GetServerTime()}] Invalid json object request");
                        return Results.BadRequest("Invalid json object request");
                    }

                    var ServerFolder = Path.Combine(FolderControl.ETReportsDirectory, date);

                    if (!Directory.Exists(ServerFolder))
                    {
                        Console.WriteLine($"[{ServerProperties.GetServerTime()}] Directory: {ServerFolder} does not exist");
                        return Results.BadRequest("Directory not created yet");
                    }

                    byte[] zipBytes;
                    using (var zipStream = new MemoryStream())
                    {
                        using (var zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
                        {
                            foreach (var file in Directory.GetFiles(ServerFolder))
                            {
                                zipArchive.CreateEntryFromFile(file, Path.GetFileName(file));
                            }
                        }
                        zipStream.Position = 0;
                        zipBytes = zipStream.ToArray();
                    }

                    if (identifierIp != null)
                    {
                        var cacheEntry = new MemoryCacheEntryOptions()
                        {
                            Size = identifierIp.ToString().Length,
                        }
                        .SetSlidingExpiration(TimeSpan.FromSeconds(10))
                        .RegisterPostEvictionCallback((key, value, reason, state) =>
                        {
                            if (value is MemoryStream ms)
                            {
                                ms.Dispose();
                            }
                        });
                        UserDownloadCache.Set(cacheKey, new MemoryStream(zipBytes), cacheEntry);
                    }

                    // Set Content-Disposition header to force download as .zip
                    context.Response.Headers.ContentDisposition = $"attachment; filename=\"reports_{date}.zip\"";
                    return Results.File(zipBytes, "application/zip");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Exception thrown: {ex.Message}\n{ex.StackTrace}");
                    return Results.BadRequest(ex.Message);
                }

            });
            app.MapGet("archer/list-files", (HttpContext context, string? date) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(date) || !DateOnly.TryParseExact(date, "yyyy-MM-dd", out var pureDate))
                    {
                        Console.WriteLine($"Invalid date format: {date}");
                        return Results.BadRequest("Invalid date format");
                    }

                    var ServerFolder = Path.Combine(FolderControl.ETReportsDirectory, date!);

                    if (!Directory.Exists(ServerFolder))
                    {
                        Console.WriteLine($"Directory: {ServerFolder} does not exist");
                        return Results.BadRequest("Directory not created yet");
                    }

                    var ServerFiles = Directory.GetFiles(ServerFolder);

                    var FileNames = ServerFiles.Select(x => Path.GetFileName(x)).ToArray();

                    return Results.Ok(FileNames);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] An error has occurred during the listing of ET files: {ex.Message}\n{ex.StackTrace}");
                    return Results.BadRequest(ex.Message);
                }
            });

            Console.WriteLine($"[{ServerProperties.GetServerTime()}] Mapped archer endpoints");
        }
    }
}
