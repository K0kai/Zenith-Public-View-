using ArcherSolutionsServer.Connection.Programs;
using ArcherSolutionsServer.Connection.Sessions;
using ArcherSolutionsServer.Connection.SignalR;
using ArcherSolutionsServer.DirectoriesControl;
using ArcherSolutionsServer.Enums;
using ArcherSolutionsServer.Workspace.General;
using ArcherSolutionsServer.Workspace.Powerhouse;
using ArcherSolutionsServer.Workspace.Zenith;
using ArcherSolutionsServer.Workspace.Zenith.Extensions;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Runtime.Versioning;

namespace ArcherSolutionsServer.Connection.Endpoints
{
    public static class APIEndpoints
    {
        public const string SessionTokenHeader = "X-Session-Token";

        // Endpoint filter: rejects the request unless the X-Session-Token header belongs to an active, non-blacklisted session.
        private static async ValueTask<object?> RequireSession(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
        {
            var token = context.HttpContext.Request.Headers[SessionTokenHeader].FirstOrDefault();
            var session = SessionManager.Instance.GetSessionByToken(token);

            if (session == null || session.IsBlacklisted || SessionManager.Instance.IsSessionDead(session.SessionId))
                return Results.Unauthorized();

            return await next(context);
        }

        public record FileContent(byte[] Stream, string ContentType, string FileName, string Category);
        public record ObjectSerializeDTO
            (
            string ObjectString,
            string[] Paths
            );

        public static void MapGeneralAPIEndpoints(this WebApplication app)
        {
            app.MapPost("api/serialize-object", async (HttpRequest request) =>
            {
                if (request.Headers.TryGetValue("ProgramKey", out var programKey))
                {
                    if (string.IsNullOrWhiteSpace(programKey))
                        return Results.BadRequest("Invalid program key");

                    var registeredProgram = RegisteredProgramManager.Instance.GetRegisteredProgramByKey(programKey);

                    if (registeredProgram == null || !registeredProgram.HasAPIAccess)
                        return Results.BadRequest("Program does not have API access");

                    string[] allowedExtensions = [".xml", ".json"];

                    var form = await request.ReadFormAsync().ConfigureAwait(false);

                    var DTO = JsonConvert.DeserializeObject<ObjectSerializeDTO>(form["Object"].ToString());

                    if (DTO == null)
                        return Results.BadRequest("Invalid object");

                    var paths = DTO.Paths;

                    if (paths.Length >= 5)
                        return Results.BadRequest("Path is too long");

                    if (paths.Any(p => p.Length > 200))
                        return Results.BadRequest("A path name exceeds the character limits");

                    if (paths.Last(p => allowedExtensions.Contains(Path.GetExtension(p))) == null)
                        return Results.BadRequest("No valid extension for the file was detected");

                    string fullPath;
                    try
                    {
                        fullPath = registeredProgram.GetProgramStorageFolder(paths);
                    }
                    catch (UnauthorizedAccessException ex)
                    {
                        return Results.BadRequest(ex.Message);
                    }

                    await File.WriteAllTextAsync(fullPath, DTO.ObjectString);

                    return Results.Ok();
                }
                return Results.BadRequest("No program key provided");

            });
        }

        [SupportedOSPlatform("windows6.1")]
        public static void MapZenithEndpoints(this WebApplication app)
        {
            // Every zenith/* endpoint changes server state, so it requires a valid session token.
            var zenith = app.MapGroup("zenith").AddEndpointFilter(RequireSession);

            zenith.MapPost("remove-container", async (HttpRequest request, IHubContext<ZenithHub> hubContext) =>
            {
                var form = await request.ReadFormAsync().ConfigureAwait(false);
                var containerString = form["ReceiptId"].ToString();
                if (!string.IsNullOrWhiteSpace(containerString))
                {
                    var container = ContainerManager.Instance.GetContainerByReceipt(containerString);
                    if (container != null)
                    {
                        ContainerManager.Instance.EraseContainer(container);     
                        await hubContext.Clients.All.SendAsync("RemoveContainer", container.Receipt);
                        return Results.Ok();
                    }
                }
                return Results.BadRequest();
            });

            zenith.MapPost("unload-containers", async (IHubContext<ZenithHub> hubContext) =>
            {
                ContainerManager.Instance.Clear();
                await hubContext.Clients.All.SendAsync("UnloadAllContainers");
                return Results.Ok();
            });

            zenith.MapPost("load-containers", async (IHubContext<ZenithHub> hubContext) =>
            {
                ContainerManager.Instance.Clear();
                var containerFiles = Directory.GetFiles(FolderControl.ZenithContainersStorageDirectory, "*.json", SearchOption.TopDirectoryOnly);
                foreach (var file in containerFiles)
                {
                    var container = Container.Deserialize(file);
                    if (container != null)
                    {
                        ContainerManager.Instance.AddContainer(container);
                    }
                }
                await hubContext.Clients.All.SendAsync("BroadcastAllContainers");
                return Results.Ok();
            });

            zenith.MapPost("approve-container", async (HttpRequest request, IHubContext<ZenithHub> hubContext) =>
            {
                var form = await request.ReadFormAsync().ConfigureAwait(false);
                var pendingReceiptId = form["PendingReceipt"].ToString();
                var requesterId = request.Headers["SessionToken"];
                if (!string.IsNullOrWhiteSpace(pendingReceiptId))
                {
                    Debug.WriteLine(pendingReceiptId);
                    Debug.WriteLine(requesterId);

                    var pendingReceipt = PendingContainerManager.Instance.GetPendingContainerById(pendingReceiptId, requesterId);
                    if (pendingReceipt == null)
                    {
                        Debug.WriteLine("Invalid receipt Id");
                        return Results.BadRequest("Invalid receipt or requester Id");
                    }
                    ContainerManager.Instance.ApprovePendingContainer(pendingReceiptId, requesterId);
                }
                Debug.WriteLine("Empty string");
                return Results.BadRequest();
            });

            zenith.MapPost("disapprove-container", async (HttpRequest request, IHubContext<ZenithHub> hubContext) =>
            {
                var form = await request.ReadFormAsync().ConfigureAwait(false);
                var pendingReceiptId = form["PendingReceipt"].ToString();
                var requesterId = request.Headers["SessionToken"];
                if (!string.IsNullOrWhiteSpace(pendingReceiptId) && !string.IsNullOrWhiteSpace(requesterId))
                {
                    var pendingReceipt = PendingContainerManager.Instance.GetPendingContainerById(pendingReceiptId, requesterId);
                    if (pendingReceipt == null)
                        return Results.BadRequest("Invalid receipt Id");
                    else
                    {
                        PendingContainerManager.Instance.RemovePendingContainer(pendingReceipt);
                        await hubContext.Clients.User(requesterId!).SendAsync("RemovePendingContainer", pendingReceipt.Receipt);
                        return Results.Ok();
                    }
                }
                return Results.BadRequest();
            });

            zenith.MapPost("parse-scan", async (HttpRequest request, IHubContext<ZenithHub> hubContext) =>
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest("Not a form request");

                if (OcrJobQueue.IsFull())
                    return Results.BadRequest("Server is busy, please wait and try again later.");


                var requesterId = request.Headers["SessionToken"].ToString().Trim();

                if (OcrJobQueue.ContainsIdentifier(requesterId))
                    return Results.BadRequest("Please wait for your request to be proccessed before sending another");

                foreach (var header in request.Headers)
                {
                    Debug.WriteLine(header.Key);
                }
                Debug.WriteLine(requesterId);
                var form = await request.ReadFormAsync().ConfigureAwait(false);
                var Source = form["Source"].ToString();
                Debug.WriteLine(Source);
                var files = form.Files;

                Console.WriteLine($"Files count: {files.Count}");

                // Copy all files to memory before queuing the job
                var fileBuffers = new List<FileObject>();
                foreach (var file in files)
                {
                    if (file.FileName.EndsWith("pdf", StringComparison.OrdinalIgnoreCase) && file.Headers.ContentType.Contains("application/pdf"))
                    {
                        using var ms = new MemoryStream();
                        await file.CopyToAsync(ms).ConfigureAwait(false);
                        var fileObj = new FileObject(file.FileName, ms.ToArray());
                        fileBuffers.Add(fileObj);
                    }
                }

                Debug.WriteLine("Files passed to buffers");

                var ocrJob = new OcrJob(fileBuffers) { Identifier = requesterId};
                Debug.WriteLine("Enqueueing ocr job");
                try
                {
                    OcrJobQueue.Enqueue(ocrJob);
                    Debug.WriteLine("Enqueued");
                }
                catch (Exception ex)
                {
                    if (ex is InvalidOperationException)
                    {
                        return Results.BadRequest("Please wait for your request to be proccessed before sending another");
                    }
                }
                OcrJobQueue.Start();
                Debug.WriteLine("Started ocr job");

                // Fire-and-forget background task that awaits the OCR completion asynchronously
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string? ocrText = null;

                        // Prefer awaiting the TaskCompletionSource if present to avoid polling
                        if (ocrJob.Completion != null)
                        {
                            try
                            {
                                // Wait for the OCR job result asynchronously
                                ocrText = await ocrJob.Completion.Task.ConfigureAwait(false);
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"OCR completion faulted: {ex}");
                            }
                        }
                        else
                        {
                            // Fallback: non-blocking polling
                            while (ocrJob.Result == null)
                            {
                                await Task.Delay(100).ConfigureAwait(false);
                            }

                            if (ocrJob.Result is string s)
                                ocrText = s;
                        }

                        Debug.WriteLine("Loop over");

                        if (!string.IsNullOrEmpty(ocrText))
                        {
                            Debug.WriteLine("Parsing containers now");
                            var pendingContainers = ContainerParser.ParseMultipleFromText(ocrText, ["OCR_FILE_SPLIT"], treatContainers: true);

                            foreach (var container in pendingContainers)
                            {
                                Debug.WriteLine($"Sending container: {container.Receipt}");
                                container.Source = Source;
                                container.SetIdentifier(requesterId);
                                await hubContext.Clients.User(requesterId).SendAsync("GetPendingContainer", container).ConfigureAwait(false);
                                PendingContainerManager.Instance.AddPendingContainer(container);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log unexpected background exceptions
                        Debug.WriteLine($"Background OCR handling exception: {ex}");
                    }
                    finally
                    {
                        Debug.WriteLine("Ocr job complete");
                    }
                });

                Debug.WriteLine("Ran await task");

                return Results.Ok();
            });

            zenith.MapPost("upload-files", async (FileContent[] files) =>
            {
                if (files == null || files.Length == 0)
                {
                    Console.WriteLine($"[{ServerProperties.GetServerTime()}] An attempt to upload files from Zenith has failed, there were no files");
                    return Results.BadRequest("No files in request.");
                }

                var allowedMimeTypes = new HashSet<string> { "application/pdf", "image/png" }; // Example
                var maxFileSize = 50 * 1024 * 1024; // 10 MB

                foreach (var file in files)
                {
                    // 1. Validate MIME type
                    if (!allowedMimeTypes.Contains(file.ContentType))
                    {
                        Console.WriteLine($"[{ServerProperties.GetServerTime()}] A mime type passed is not allowed: {file.ContentType}");
                        return Results.BadRequest($"File type {file.ContentType} is not allowed.");
                    }

                    // 2. Validate file size
                    if (file.Stream.Length > maxFileSize)
                    {
                        Console.WriteLine($"[{ServerProperties.GetServerTime()}] The file exceeds the size limit");
                        return Results.BadRequest($"File {file.FileName} exceeds size limit.");
                    }

                    // 3. Sanitize file name

                    var safeFileName = file.FileName;

                    foreach (var c in Path.GetInvalidFileNameChars())
                    {
                        safeFileName = safeFileName.Replace(c, '_');
                    }

                    foreach (var c in Path.GetInvalidPathChars())
                    {
                        safeFileName = safeFileName.Replace(c, '_');
                    }

                    safeFileName = $"{Path.GetFileNameWithoutExtension(safeFileName)}{MimeTypesEnum.MimeTypes[file.ContentType]}";

                    // 4. Determine output path
                    var outputPath = file.Category.ToLower() switch
                    {
                        "etreport" => Path.Combine(FolderControl.ETReportsDirectory, DateTime.Today.ToString("yyyy-MM-dd")),
                        _ => FolderControl.TrashDirectory
                    };

                    if (!Directory.Exists(outputPath))
                        Directory.CreateDirectory(outputPath);

                    try
                    {
                        var fullPath = Path.Combine(outputPath, safeFileName);
                        await File.WriteAllBytesAsync(fullPath, file.Stream);
                    }
                    catch (Exception ex)
                    {
                        // Log error, but don't leak details to client
                        Console.WriteLine($"[{ServerProperties.GetServerTime()}] Exception during file upload: {ex.Message}");
                        Debug.WriteLine(ex.StackTrace);
                        return Results.StatusCode(500);
                    }
                }
                return Results.Ok("Files uploaded successfully.");
            });
        }
    }
}
