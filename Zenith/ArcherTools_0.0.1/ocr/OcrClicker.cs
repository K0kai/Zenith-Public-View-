using System.Diagnostics;
using System.Drawing.Imaging;
using ArcherTools_0._0._1.utilities;
using ArcherTools_0._0._1.utilities.strings;
using InputSimulatorEx;
using Tesseract;

public class OcrClicker
{
    private static readonly InputSimulator inputSimulator = new();
    private Screen? ScreenToSearch { get; set; } = Screen.PrimaryScreen; // Default to primary screen
    private float ThresholdOverride { get; set; } = -1.0f;

    public OcrClicker(Screen? overrideScreen = null, float threshold = -1.0f)
    {
        if (overrideScreen != null)
        {
            ScreenToSearch = overrideScreen; // Set the screen to search on
        }
        ThresholdOverride = threshold;
    }
    public OcrClicker()
    {
        // Default constructor, uses primary screen
    }

    /// <summary>
    /// Uses InputSimulator to click on a desired point in a screen.
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="Screen"></param>
    private static void ClickAt(int x, int y, Screen? Screen = null)
    {
        if (Screen == null)
            Screen = Screen.PrimaryScreen;

        x = x * 65535 / (Screen.Bounds.Width - 1);
        y = y * 65535 / (Screen.Bounds.Height - 1);

        inputSimulator.Mouse.MoveMouseTo(x, y);

        inputSimulator.Mouse.LeftButtonClick();
    }

    /// <summary>
    /// Attemps to find and click at a chosen text from a rectangle area in the screen.
    /// </summary>
    /// <param name="targetText"></param>
    /// <param name="region"></param>
    /// <param name="threshold"></param>
    /// <returns></returns>
    public bool ClickText(string targetText, Rectangle region, double threshold = 0.75)
    {
        if (ThresholdOverride >= 0.0f)
        {
            threshold = ThresholdOverride;
        }
        using (Bitmap bmp = new Bitmap(region.Width, region.Height))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(region.Location, Point.Empty, region.Size);
            }
            Debug.WriteLine($"Searching region: {region}");
            // Preprocess (binarize)
            using (Bitmap processedBmp = Upscale(Binarize(bmp), 4))
            {
                using (var ms = new MemoryStream())
                {
                    processedBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    ms.Position = 0;
                    using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                    {
                        engine.DefaultPageSegMode = PageSegMode.Auto; // Speed hint
                        using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                        using (var page = engine.Process(pix))
                        {
                            var iter = page.GetIterator();
                            iter.Begin();
                            do
                            {
                                string word = iter.GetText(PageIteratorLevel.Word);
                                if (!string.IsNullOrEmpty(word))
                                {
                                    var similarity = Strings.LevenshteinCompare(word, targetText);
#if DEBUG
                                    Debug.WriteLine($"Detected word: {word}");
#endif
                                    if (word.Contains(targetText, StringComparison.OrdinalIgnoreCase) | similarity >= threshold)
                                    {
                                        if (iter.TryGetBoundingBox(PageIteratorLevel.Word, out var bbox))
                                        {
                                            var screenXOffset = ScreenToSearch.Primary ? 0 : ScreenToSearch.Bounds.X;
                                            int clickX = bbox.X1 + region.X + (bbox.Width / 2);
                                            int clickY = bbox.Y1 + region.Y + (bbox.Height / 2);
                                            int rectX = bbox.X1 + region.X;
                                            int rectY = bbox.Y1 + region.Y;
                                            int rectWidth = bbox.Width;
                                            int rectHeight = bbox.Height;

                                            Debug.WriteLine($"Clicking on \"{word}\" at {clickX}, {clickY}");
                                            ClickAt(clickX, clickY, ScreenToSearch);
                                            //Store(targetText, Rectangle.Inflate(new Rectangle(rectX, rectY, rectWidth, rectHeight), 7, 7)); ; // Store a small rectangle around the click point
                                            return true;
                                        }
                                    }
                                }
                            } while (iter.Next(PageIteratorLevel.Word));
                            Debug.WriteLine("Target text not found.");
                        }
                    }
                }
            }
        }
        return false;
    }

    /// <summary>
    /// Void version of the same ClickText method.
    /// </summary>
    /// <param name="targetText"></param>
    /// <param name="region"></param>
    /// <param name="threshold"></param>
    public void ClickTextVoid(string targetText, Rectangle region, double threshold = 0.75)
    {
        ClickText(targetText, region, threshold);
    }

    /// <summary>
    /// Attempts to find a text in a screen and click on it.
    /// </summary>
    /// <param name="targetText"></param>
    /// <param name="threshold"></param>
    public bool ClickTextOnFullScreen(string targetText, double threshold = 0.75)
    {
        if (ThresholdOverride >= 0.0f)
        {
            threshold = ThresholdOverride;
        }

        var screenBounds = ScreenToSearch.Bounds;

        using (Bitmap bmp = new Bitmap(screenBounds.Width, screenBounds.Height))
        {
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(screenBounds.Left, screenBounds.Top, 0, 0, bmp.Size);
            }


            // Preprocess (binarize)
            using (Bitmap processedBmp = bmp)
            {
                using (var ms = new MemoryStream())
                {
                    processedBmp.Save(ms, System.Drawing.Imaging.ImageFormat.Bmp);
                    ms.Position = 0;

                    using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default))
                    {
                        engine.DefaultPageSegMode = PageSegMode.SingleBlock; // Speed hint
                        using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                        using (var page = engine.Process(pix))
                        {
                            var iter = page.GetIterator();
                            iter.Begin();

                            do
                            {
                                string word = iter.GetText(PageIteratorLevel.Word);
                                if (!string.IsNullOrEmpty(word))
                                {
                                    Debug.WriteLine($"Detected word: {word}");
                                    var similarity = Strings.LevenshteinCompare(word, targetText);

                                    if (word.Contains(targetText, StringComparison.OrdinalIgnoreCase) | similarity >= threshold)
                                    {
                                        if (iter.TryGetBoundingBox(PageIteratorLevel.Word, out var bbox))
                                        {
                                            var screenXOffset = ScreenToSearch.Primary ? 0 : ScreenToSearch.Bounds.X;
                                            int clickX = bbox.X1 + screenXOffset + (bbox.Width / 2);
                                            int clickY = bbox.Y1 + (bbox.Height / 2);
                                            int rectX = bbox.X1 + screenXOffset;
                                            int rectY = bbox.Y1;
                                            int rectWidth = bbox.Width;
                                            int rectHeight = bbox.Height;

                                            Debug.WriteLine($"Clicking on \"{word}\" at {clickX}, {clickY}");

                                            ClickAt(clickX, clickY);
                                            var storedRect = Rectangle.Inflate(new Rectangle(rectX, rectY, rectWidth, rectHeight), 7, 7);
                                            //Store(targetText, storedRect); // Store a small rectangle around the click point
                                            return true;
                                        }
                                    }
                                }
                            } while (iter.Next(PageIteratorLevel.Word));

                            Debug.WriteLine("Target text not found.");
                        }
                    }
                }
            }
        }
        return false;
    }

    public void OcrImage(string imagePath, PageSegMode pgSegMode = PageSegMode.Auto, EngineMode engineMode = EngineMode.Default)
    {
        using (var engine = new TesseractEngine(@"./tessdata", "eng", engineMode))
        {
            engine.SetVariable("tessedit_char_whitelist", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.-,_ ");
            using (var img = Pix.LoadFromFile(imagePath))
            {
                using (var page = engine.Process(img, pgSegMode))
                {
                    string text = page.GetText();
                    ClipboardHelper.SetClipboardData(text);
                }
            }
        }
    }

    public string? OcrImage(Bitmap image, PageSegMode pgSegMode = PageSegMode.Auto, EngineMode engineMode = EngineMode.Default)
    {
        using (image)
        {
            using (var engine = new TesseractEngine(@"./tessdata", "eng", engineMode))
            {
                engine.SetVariable("tessedit_char_whitelist", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-, ");

                // Convert Bitmap to byte[] via MemoryStream
                using (var ms = new MemoryStream())
                {
                    image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    ms.Position = 0;

                    // Load Pix from in-memory bytes
                    using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                    {
                        using (var page = engine.Process(pix, pgSegMode))
                        {
                            string text = page.GetText();
#if DEBUG
                            ClipboardHelper.SetClipboardData(text);
#endif
                            return text;
                        }
                    }
                }
            }
        }
    }

    public IEnumerable<string>? OcrImages(IEnumerable<Bitmap> images, PageSegMode pgSegMode = PageSegMode.Auto, EngineMode engineMode = EngineMode.Default)
    {
        List<string> FoundTexts = new List<string>();

        using (var engine = new TesseractEngine(@"./tessdata", "eng", engineMode))
        {
            foreach (var image in images)
            {
                using (image)
                {

                    engine.SetVariable("tessedit_char_whitelist", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-, ");

                    // Convert Bitmap to byte[] via MemoryStream
                    using (var ms = new MemoryStream())
                    {
                        image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        ms.Position = 0;

                        // Load Pix from in-memory bytes
                        using (var pix = Pix.LoadFromMemory(ms.ToArray()))
                        {
                            using (var page = engine.Process(pix, pgSegMode))
                            {
                                string text = page.GetText();
#if DEBUG
                                ClipboardHelper.SetClipboardData(text);
#endif
                                FoundTexts.Add(text);
                            }
                        }
                    }
                }
            }
        }
        return FoundTexts;
    }


    private static Bitmap Binarize(Bitmap original, byte threshold = 128)
    {
        Bitmap bw = new Bitmap(original.Width, original.Height, PixelFormat.Format24bppRgb);

        var rect = new Rectangle(0, 0, original.Width, original.Height);
        var origData = original.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
        var bwData = bw.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);

        unsafe
        {
            byte* origScan0 = (byte*)origData.Scan0;
            byte* bwScan0 = (byte*)bwData.Scan0;

            int stride = origData.Stride;

            for (int y = 0; y < original.Height; y++)
            {
                byte* origRow = origScan0 + (y * stride);
                byte* bwRow = bwScan0 + (y * stride);

                for (int x = 0; x < original.Width; x++)
                {
                    byte b = origRow[x * 3];
                    byte g = origRow[x * 3 + 1];
                    byte r = origRow[x * 3 + 2];

                    byte gray = (byte)((r + g + b) / 3);

                    byte bwColor = gray > threshold ? (byte)255 : (byte)0;

                    bwRow[x * 3] = bwColor;      // B
                    bwRow[x * 3 + 1] = bwColor;  // G
                    bwRow[x * 3 + 2] = bwColor;  // R
                }
            }
        }

        original.UnlockBits(origData);
        bw.UnlockBits(bwData);

        return bw;
    }

    private static Bitmap Upscale(Bitmap original, int scale)
    {
        Bitmap upscaled = new Bitmap(original.Width * scale, original.Height * scale, PixelFormat.Format24bppRgb);

        for (int y = 0; y < original.Height; y++)
        {
            for (int x = 0; x < original.Width; x++)
            {
                Color pixelColor = original.GetPixel(x, y);

                // Fill the scaled area with the pixel color
                for (int dy = 0; dy < scale; dy++)
                {
                    for (int dx = 0; dx < scale; dx++)
                    {
                        upscaled.SetPixel(x * scale + dx, y * scale + dy, pixelColor);
                    }
                }
            }
        }

        return upscaled;
    }

}
