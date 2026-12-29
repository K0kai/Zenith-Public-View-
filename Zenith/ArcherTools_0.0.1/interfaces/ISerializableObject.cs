using System.Text.Json;

namespace ArcherTools_0._0._1.interfaces
{
    public interface ISerializableObject
    {
        public string FileName { get; set; } // Name of the file to serialize to
        public string FilePath { get; set; } // Full path of the file to serialize to
        async Task SerializeToFileAsync(string FilePath, JsonSerializerOptions? OverrideOptions = null, bool overwrite = true) { }
        abstract static object? DeserializeFromFile(string filePath);
    }
}
