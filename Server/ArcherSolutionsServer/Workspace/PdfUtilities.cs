using PdfiumViewer;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.Versioning;

namespace ArcherSolutionsServer.Workspace
{
    public static class PdfUtilities
    {
        /// <summary>
        /// Converts pdf pages into images, and returns their paths as a list.
        /// </summary>
        /// <param name="pdfPath"></param>
        /// <param name="outputFolder"></param>
        /// <param name="Rotation"></param>
        /// <returns></returns>
        [SupportedOSPlatform("windows6.1")]
        public static List<string> ConvertPdfToImages(string pdfPath, string outputFolder, RotateFlipType Rotation = RotateFlipType.RotateNoneFlipNone)
        {
            List<string> pages = new List<string>();
            using (var document = PdfDocument.Load(pdfPath))
            {
                for (int i = 0; i < document.PageCount; i++)
                {
                    try
                    {
                        var outputPath = Path.Combine(outputFolder, $"{Path.GetFileNameWithoutExtension(pdfPath)}page_{i}.png");
                        var pageSizes = document.PageSizes[i];
                        double zoomFactor = 3.5;
                        int width = (int)(pageSizes.Width * zoomFactor);
                        int height = (int)(pageSizes.Height * zoomFactor);
                        var image = document.Render(i, width, height, dpiX: 900, dpiY: 900, PdfRenderFlags.Grayscale);

                        image.RotateFlip(Rotation);
                        image.Save(outputPath);
                        pages.Add(outputPath);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"{ex.Message} during PDF to Image Conversion");
                    }
                }
            }
            return pages;
        }
        /// <summary>
        /// Converts pdf pages into images, but instead of saving to disk, stores them in memory.
        /// </summary>
        /// <param name="pdfPath"></param>
        /// <param name="Rotation"></param>
        /// <returns></returns>
        [SupportedOSPlatform("windows6.1")]
        public static List<Bitmap> ConvertPdfToBitmap(string pdfPath, RotateFlipType Rotation = RotateFlipType.RotateNoneFlipNone)
        {
            List<Bitmap> pages = new();
            using (var document = PdfDocument.Load(pdfPath))
            {
                for (int i = 0; i < document.PageCount; i++)
                {
                    try
                    {
                        var pageSizes = document.PageSizes[i];
                        double zoomFactor = 3.5;
                        int width = (int)(pageSizes.Width * zoomFactor);
                        int height = (int)(pageSizes.Height * zoomFactor);
                        var image = document.Render(i, width, height, dpiX: 600, dpiY: 600, PdfRenderFlags.Grayscale);
                        image.RotateFlip(Rotation);

                        Bitmap bitmap;
                        if (image is Bitmap bmp)
                        {
                            bitmap = bmp;
                        }
                        else
                        {
                            bitmap = new Bitmap(image);
                            image.Dispose(); // Dispose original image if needed
                        }
                        pages.Add(bitmap);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"{ex.Message} during PDF to Image Conversion");
                    }
                }
            }
            return pages;
        }
        /// <summary>
        /// Converts a pdf file in memory to a bitmap.
        /// </summary>
        /// <param name="pdfBytes"></param>
        /// <param name="Rotation"></param>
        /// <param name="dpi"></param>
        /// <returns></returns>
        [SupportedOSPlatform("windows6.1")]
        public static List<Bitmap> ConvertPdfToBitmap(byte[] pdfBytes, RotateFlipType Rotation = RotateFlipType.RotateNoneFlipNone, int dpi = 150)
        {
            var pages = new List<Bitmap>();

            using var ms = new MemoryStream(pdfBytes);

            ms.Position = 0;

            Debug.WriteLine("Converting");

            using (var document = PdfDocument.Load(ms))
            {
                for (int i = 0; i < document.PageCount; i++)
                {
                    var pageSizes = document.PageSizes[i];
                    double zoomFactor = 3.5;
                    int width = (int)(pageSizes.Width * zoomFactor);
                    int height = (int)(pageSizes.Height * zoomFactor);
                    var image = document.Render(i, width, height, dpiX: 600, dpiY: 600, PdfRenderFlags.Grayscale);
                    image.RotateFlip(Rotation);

                    Bitmap bitmap;
                    if (image is Bitmap bmp)
                    {
                        bitmap = bmp;
                    }
                    else
                    {
                        bitmap = new Bitmap(image);
                        image.Dispose(); // Dispose original image if needed
                    }
                    pages.Add(bitmap);
                }
            }

            return pages;
        }
    }
}
