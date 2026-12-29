using System.Drawing;
using System.Reflection;
using System.Runtime.Versioning;
using Tesseract;

namespace ArcherSolutionsServer.Tesseract
{
    public class TesseractReader : IDisposable
    {
        private TesseractEngine? Engine;

        public TesseractReader()
        {
            var exeFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var tessdataPath = Path.Combine(exeFolder, "Tesseract", "tessdata");

            Engine = new TesseractEngine(tessdataPath, "eng", EngineMode.Default);
        }

        public TesseractReader(string dataPath, string language)
        {
            Engine = new TesseractEngine(dataPath, language);
        }

        public void Dispose()
        {
            Engine?.Dispose();
            GC.SuppressFinalize(this);
        }

        public string ReadText<T>(T image)
        {
            if (Engine is null)
                throw new InvalidOperationException("Tesseract Engine not initialized.");

            return image switch
            {
                string path when File.Exists(path) => ProcessPix(Pix.LoadFromFile(path)),
                Pix pix => ProcessPix(pix),
                Bitmap bmp => ProcessPix(PixConverter.ToPix(bmp)),
                string => throw new FileNotFoundException("Invalid image path."),
                _ => throw new ArgumentException($"Unsupported type: {typeof(T).Name}")
            };
        }

        private string ProcessPix(Pix img)
        {
            using (img)
            {
                using var page = Engine?.Process(img);
                return page?.GetText() ?? string.Empty;
            }
        }

        [SupportedOSPlatform("windows6.1")]
        public Bitmap GetBoundingBoxes<T>(T image)
        {
            var Boxes = new List<Rect>();

            if (Engine is null)
                throw new InvalidOperationException("Tesseract Engine not initialized.");

            Pix? imgPix = image switch
            {
                string str when File.Exists(str) => Pix.LoadFromFile(str),
                Pix pix => pix,
                Bitmap bmp => PixConverter.ToPix(bmp),
                _ => null
            };

            if (imgPix == null)
                throw new ArgumentNullException(nameof(image), "Image was not successfully converted");

            var Words = GetWords(imgPix);

            return DrawBoxes(Words, PixConverter.ToBitmap(imgPix));
        }

        [SupportedOSPlatform("windows6.1")]
        private static Bitmap DrawBoxes(IEnumerable<(string, Rect)> boxes, Bitmap bitmap)
        {
            using var graphics = Graphics.FromImage(bitmap);
            foreach (var box in boxes)
            {
                graphics.DrawRectangle(Pens.Red, box.Item2.ToRectangle());
            }
            return bitmap;
        }

        private IEnumerable<(string, Rect)> GetWords(Pix img)
        {
            if (Engine is null)
                throw new InvalidOperationException("Tesseract Engine not initialized.");

            var results = new List<(string, Rect)>();

            using var page = Engine.Process(img);
            using var iter = page.GetIterator();
            iter.Begin();

            do
            {
                if (iter.TryGetBoundingBox(PageIteratorLevel.Word, out var rect))
                {
                    var word = iter.GetText(PageIteratorLevel.Word);
                    if (!string.IsNullOrWhiteSpace(word))
                        results.Add((word.Trim(), rect));
                }
            }
            while (iter.Next(PageIteratorLevel.Word));

            return results;

        }

    }

    public static class RectExtensions
    {
        public static Rectangle ToRectangle(this Rect rect)
        {
            return new Rectangle(rect.X1, rect.Y1, rect.Width, rect.Height);
        }
    }
}
