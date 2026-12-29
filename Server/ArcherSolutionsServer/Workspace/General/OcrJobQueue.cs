using ArcherSolutionsServer.Connection.Discord;
using ArcherSolutionsServer.Tesseract;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.Versioning;

namespace ArcherSolutionsServer.Workspace.General
{
    public static class OcrJobQueue
    {
        public static Queue<OcrJob> Queue { get; private set; } = new(Limit);
        public static SemaphoreSlim Signal { get; private set; } = new(Bot.BotInstance?.Config.OcrJob.MaxProcessPerLoop ?? 1);
        private static readonly object _lock = new();
        private static bool IsRunning { get; set; } = false;
        private static readonly int Limit = Bot.BotInstance?.Config.OcrJob.QueueLimit ?? 3;

        public static void Enqueue(OcrJob job)
        {
            if (IsFull())
            {
                Debug.WriteLine("Queue full");
                return;
            }

            if (!string.IsNullOrWhiteSpace(job.Identifier) && Queue.Any(x => x.Identifier == job.Identifier))
                throw new InvalidOperationException("A request with this identifier is already registered, duplicates are not allowed");

            lock (_lock)
            {
                Queue.Enqueue(job);
            }
        }

        public static bool ContainsIdentifier(string id)
        {
            return Queue.Any(x => x.Identifier == id);
        }

        public static bool IsFull()
        {
            return Queue.Count >= Limit;
        }

        [SupportedOSPlatform("windows6.1")]
        public static void Start()
        {
            if (IsRunning) return;
            IsRunning = true;

            Task.Run(ProcessLoop);
        }
        [SupportedOSPlatform("windows6.1")]
        private static async Task ProcessLoop()
        {
            while (true)
            {
                await Signal.WaitAsync();
                OcrJob? job = null;
                lock (_lock)
                {
                    if (Queue.Count > 0)
                    {
                        job = Queue.Dequeue();
                    }
                    else
                    {
                        IsRunning = false;
                        Signal.Release();
                        break;
                    }
                }

                if (job == null) continue;

                try
                {
                    var result = await ProcessJob(job);
                    job.Completion.TrySetResult(result);
                }
                catch (Exception ex)
                {
                    job.Completion.TrySetException(ex);
                }
                finally
                {
                    Signal.Release();
                }
            }
        }

        [SupportedOSPlatform("windows6.1")]
        private static async Task<string> ProcessJob(OcrJob job)
        {
            var results = new ConcurrentBag<string>();

            // Limit concurrency to half the logical cores (safe for CPU-heavy OCR)
            int maxConcurrency = Bot.BotInstance?.Config.OcrJob.MaxThreads ?? Environment.ProcessorCount/2;
            using var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);

            var fileCount = job.Files.Count;

            var tasks = job.Files.AsParallel().Select(async file =>
            {
                await semaphore.WaitAsync();
                try
                {
                    // Load PDF bytes from job (already buffered before enqueuing)
                    var pdfBytes = file.DataBytes;

                    // Render pages to bitmaps at 100 DPI (faster and still accurate)
                    var bitmaps = PdfUtilities.ConvertPdfToBitmap(pdfBytes,
                        System.Drawing.RotateFlipType.RotateNoneFlipNone, dpi: 100);

                    // Create one engine per file for reuse across all pages
                    using var tr = new TesseractReader();

#pragma warning disable CS1998 // Async method lacks 'await' operators and will run synchronously
                    var pageTasks = bitmaps.Select(async bitmap =>
                    {
                        var text = tr.ReadText(bitmap);
                        results.Add(text);
                        bitmap.Dispose();
                    });
#pragma warning restore CS1998 // Async method lacks 'await' operators and will run synchronously

                    await Task.WhenAll(pageTasks);

                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[OCR] Error processing {file.FileName}: {ex.Message}");
                }
                finally
                {
                    semaphore.Release();
                    Debug.WriteLine($"{fileCount} files to go");
                    --fileCount;
                }
            });

            await Task.WhenAll(tasks);

            Debug.WriteLine("End of file processing");

            var finalResult = string.Join("\nOCR_FILE_SPLIT\n", results);
            job.Result = finalResult;
            // Step 3 — combine results
            return finalResult;
        }

    }
}
