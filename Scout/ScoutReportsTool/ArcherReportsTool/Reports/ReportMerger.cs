using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace Scout.Reports
{
    public static class ReportMerger
    {
        public static void MergePDFs(string[] firstFiles, string[] otherFiles, string outputFile)
        {
            using (PdfDocument output = new PdfDocument())
            {
                // Step 1: Add the "first PDFs" at the beginning
                foreach (string file in firstFiles)
                {
                    using (PdfDocument input = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                    {
                        foreach (PdfPage page in input.Pages)
                        {
                            var newPage = output.AddPage(page);
                        }
                    }
                }

                // Step 2: Add all the other PDFs after
                foreach (string file in otherFiles)
                {
                    using (PdfDocument input = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                    {
                        foreach (PdfPage page in input.Pages)
                        {
                            var newPage = output.AddPage(page);
                        }
                    }
                }

                // Save result
                output.Save(outputFile);
            }
        }
    }
}
