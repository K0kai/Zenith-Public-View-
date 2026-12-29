using ArcherSolutionsServer.Workspace.Scout;
using ScoutProfiles.User;

namespace ArcherSolutionsServer.Connection.Endpoints
{
    public static class ScoutEndpointExtension
    {
        public static void MapScoutEndpoints(this WebApplication app)
        {
            app.MapGet("/scout/ping", () => "Pong from Scout Endpoint");

            app.MapGet("/scout/status", () => new { status = "Scout Endpoint is running", timestamp = DateTime.UtcNow });

            app.MapPost("/scout/reports/user_report", async (HttpRequest request) =>
            {
                if (!request.HasFormContentType)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Content-Type must be multipart/form-data");
                    return Results.BadRequest("Content-Type must be multipart/form-data");
                }

                var form = await request.ReadFormAsync();
                var file = form.Files.GetFile("file");
                var userReportJson = form["userReport"];

                Console.WriteLine($"[{ServerProperties.GetServerTime()}] Received file: {file?.FileName} | size: {file?.Length} ");



                if (string.IsNullOrEmpty(userReportJson) || file == null)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Missing userReport or file");
                    return Results.BadRequest("Missing userReport or file");
                }

                UserReport? userReport;
                try
                {
                    userReport = System.Text.Json.JsonSerializer.Deserialize<UserReport>(userReportJson!);
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Received user report: {userReport?.ReportName} ");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Invalid userReport JSON");
                    return Results.BadRequest($"Invalid userReport JSON: {ex.Message}");
                }
                var fileBytes = new byte[0];
                try
                {
                    fileBytes = GenerateUserReport.MakeReport(userReport, file);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] Error while processing sheet: {ex.Message}\n{ex.StackTrace}");
                    return Results.BadRequest("Something went wrong with your request");
                }

                return Results.Ok(new { fileBytes = Convert.ToBase64String(fileBytes) });
            });



        }
    }
}
