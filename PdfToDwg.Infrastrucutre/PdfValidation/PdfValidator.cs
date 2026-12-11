using System.IO;
using PdfToDwg.Application.Interfaces;
using PdfToDwg.Domain.Models;
using System.Threading.Tasks;

namespace PdfToDwg.Infrastructure.PdfValidation
{
    public class PdfValidator : IPdfValidator
    {
        public Task<PdfAnalysisResult> ValidateAsync(string filePath)
        {
            // Check whether the file exists
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("PDF file not found.");
            }

            // Check whether the file extension is PDF
            if (Path.GetExtension(filePath).ToLower() != ".pdf")
            {
                throw new InvalidDataException("Selected file is not a PDF.");
            }


            // Check whether the file has a valid PDF signature
            using (FileStream stream = File.OpenRead(filePath))
            {
                byte[] header = new byte[5];

                stream.ReadExactly(header, 0, 5);

                string signature = System.Text.Encoding.ASCII.GetString(header);

                if (signature != "%PDF-")
                {
                    throw new InvalidDataException("The selected file is not a valid PDF.");
                }
            }


            throw new NotImplementedException();
        }
    }
}