using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArcherTools_0._0._1.utilities.classes
{
    public class FileItem
    {
        public string FileName { get; set; } = string.Empty;
        public string FileExtension { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public FileItem()
        {

        }
        public FileItem(string filePath)
        {
            FileName = Path.GetFileNameWithoutExtension(filePath);
            FileExtension = Path.GetExtension(filePath);
            FilePath = filePath;
        }

        public override string ToString()
        {
            return $"{FileName}{FileExtension}";
        }
    }
}
