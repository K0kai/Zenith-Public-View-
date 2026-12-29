namespace ArcherSolutionsServer.Enums
{
    public static class MimeTypesEnum
    {
        public static Dictionary<string, string> MimeTypes = new Dictionary<string, string>()
        {
            { "image/png", ".png" },
            { "image/jpeg", ".jpg" },
            { "application/pdf", ".pdf" },
            { "text/plain", ".txt" },
            {"", "" },
            {" ", " " },
        };
    }
}
