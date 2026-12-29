namespace ArcherSolutionsServer.Workspace.General
{
    public record FileObject(string FileName, byte[] DataBytes);
    public class OcrJob
    {
        public string? Identifier { get; set; } = null;
        public List<FileObject> Files { get; set; }
        public TaskCompletionSource<string> Completion { get; set; } = new TaskCompletionSource<string>();
        public object? Result { get; set; } = null;

        public OcrJob(List<FileObject> files)
        {
            Files = files;
        }
    }
}
