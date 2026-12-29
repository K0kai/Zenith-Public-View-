using System.Diagnostics;
using System.Reflection;
using ArcherTools_0._0._1.cfg;
using ArcherTools_0._0._1.classes.tasks;
using ArcherTools_0._0._1.utilities.auth;
using ArcherTools_0._0._1.utilities.handlers;

namespace ArcherTools_0._0._1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            TaskManager.InitializeList();
            Task.Run(async () =>
            {
                try
                {
                    SerializationHandler.StartAutoFlash();
                    await CreateVersionTextFile();
#if !DEBUG
                    await RunUpdaterProgram();
#endif
                }
                catch (Exception)
                {
                    Debug.WriteLine("Error creating a version txt file.");
                }
            });

            AppDomain.CurrentDomain.ProcessExit += CurrentDomain_ProcessExit;

            Application.Run(new MainArcherWindow());

        }

        private static void CurrentDomain_ProcessExit(object? sender, EventArgs e)
        {
            //OutlookHandler.ReleaseObjects();
            if (UserConfiguration.CurrentUserCfg != null)
            {
                UserConfiguration.CurrentUserCfg.SerializeCfg();
            }
        }

        private static async Task CreateVersionTextFile()
        {
            string? versionText = Assembly.GetExecutingAssembly().GetName().Version?.ToString();
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "version.txt");
            // Check if the file already exists
            if (!File.Exists(filePath))
            {
                // Create the file and write the version text
                File.WriteAllText(filePath, versionText);
            }
            else
            {
                try
                {
                    // Optionally, you can update the file if it already exists
                    var existing_content = File.ReadAllText(filePath);
                    if (Version.Parse(existing_content) != Version.Parse(versionText))
                    {
                        // Update the file with the new version text
                        File.WriteAllText(filePath, versionText);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error while checking and updating version file: {ex.Message}");
                }
            }
        }
        private static async Task RunUpdaterProgram()
        {
            var Updater = new TcpRequestSender();
            if (File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "version.txt")))
            {
                Debug.WriteLine("Version file found.");
            }
            else
            {
                Debug.WriteLine("Version file not found.");
                return;
            }
            await Updater.TryCheckUpdate(File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "version.txt")))
                .ContinueWith(task =>
                {
                    if (task.Result.Equals("UPDATE_FOUND", StringComparison.OrdinalIgnoreCase))
                    {
                        Debug.WriteLine("Update available.");
                        string updaterPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ZenithUpdater.exe");
                        if (File.Exists(updaterPath))
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = updaterPath,
                                UseShellExecute = true,
                                CreateNoWindow = true
                            });
                            Environment.Exit(0);
                        }

                        else
                        {
                            Debug.WriteLine("Updater.exe not found.");
                        }
                    }
                    else
                    {
                        Debug.WriteLine("No update available.");
                    }
                });

        }
    }
}