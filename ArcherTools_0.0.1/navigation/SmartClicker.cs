using System.Diagnostics;
using static ArcherTools_0._0._1.ocr.OcrRectCache;

namespace ArcherTools_0._0._1.navigation
{
    public class SmartClicker
    {
        public Screen? OverrideScreen { get; set; } = null; // Optional override for the screen to search on
        public OcrClicker OcrClicker { get; set; } = new(); // Instance of OcrClicker to perform OCR-based clicks
        public SmartClicker()
        {
            // Constructor logic if needed
        }
        public SmartClicker(Screen? overrideScreen, float Threshold = -1.0f)
        {
            OverrideScreen = overrideScreen; // Set the screen to search on
            OcrClicker = new OcrClicker(overrideScreen, Threshold); // Initialize OcrClicker with the specified screen
        }
        public SmartClicker(float Threshold)
        {
            OcrClicker = new OcrClicker(null, Threshold);
        }


        /// <summary>
        /// Attempts to click on a specific text within a cached rectangle or using backup methods.
        /// </summary>
        /// <param name="targetText"></param>
        /// <param name="BackupPWHClickAt1"></param>
        /// <param name="BackupPWHClickAt2"></param>
        /// <param name="Rect"></param>
        /// <returns></returns>
        ///
        public async Task TryClickText(string targetText, Func<Task>? BackupPWHClickAt1 = null, Func<Task>? BackupPWHClickAt2 = null, Rectangle? Rect = null)
        {
            var clickResult = false;
            if (Retrieve(targetText) is Rectangle cachedRect)
            {
                Debug.WriteLine($"Cached rectangle found for \"{targetText}\": {cachedRect}");
                clickResult = OcrClicker.ClickText(targetText, cachedRect);
                if (clickResult)
                {
                    Debug.WriteLine($"Click successful on cached rectangle for \"{targetText}\".");
                    return; // Exit if the click was successful
                }
            }

            if (!clickResult && BackupPWHClickAt1 != null)
            {
                try
                {
                    await BackupPWHClickAt1();
                    return; // Exit if the backup click was successful
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Backup click failed: {ex.Message}");
                    if (BackupPWHClickAt2 != null)
                    {
                        try
                        {
                            await BackupPWHClickAt2();
                            return; // Exit if the second backup click was successful
                        }
                        catch (Exception ex2)
                        {
                            Debug.WriteLine($"Second backup click failed: {ex2.Message}");
                        }
                    }
                }
            }

            if (Rect.HasValue)
            {
                Debug.WriteLine($"Using provided rectangle: {Rect.Value}");
                clickResult = OcrClicker.ClickText(targetText, Rect.Value);
                return; // Exit after trying the provided rectangle

            }
            else
            {
                Debug.WriteLine("No rectangle provided. Clicking on full screen.");
                OcrClicker.ClickTextOnFullScreen(targetText);
                return; // Exit after trying full screen click
            }

        }
    }
}
