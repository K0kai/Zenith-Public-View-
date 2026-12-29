namespace Scout.Shared.Extensions
{
    public static class GraphicsExtensions
    {
        public static void DrawCircle(this Graphics g, Pen pen,
                                      float centerX, float centerY, float radius)
        {
            g.DrawEllipse(pen, centerX - radius, centerY - radius,
                          radius + radius, radius + radius);
        }

        public static void FillCircle(this Graphics g, Brush brush,
                                      float centerX, float centerY, float radius)
        {
            g.FillEllipse(brush, centerX - radius, centerY - radius,
                          radius + radius, radius + radius);
        }

        public static Image ReplaceColorInImage(this Image image, Color oldColor, Color newColor)
        {
            ArgumentNullException.ThrowIfNull(image);
            if (oldColor == newColor) return image; // No change needed
            Bitmap bitmap = new(image);
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    Color pixelColor = bitmap.GetPixel(x, y);
                    if (pixelColor.ToArgb() == oldColor.ToArgb())
                    {
                        bitmap.SetPixel(x, y, newColor);
                    }
                }
            }
            return bitmap;
        }
    }
}
