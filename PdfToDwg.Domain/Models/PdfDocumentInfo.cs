using PdfToDwg.Domain.Enums;

namespace PdfToDwg.Domain.Models
{
    public class PdfDocumentInfo
    {
        public string FileName { get; set; }

        public string FilePath { get; set; }

        public long FileSize { get; set; }

        public int TotalPages { get; set; }

        public bool IsEncrypted { get; set; }

        public PdfValidationStatus ValidationStatus { get; set; }
    }
}