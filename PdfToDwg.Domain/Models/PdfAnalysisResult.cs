using System.Collections.Generic;

using PdfToDwg.Domain.Enums;

namespace PdfToDwg.Domain.Models
{
    public class PdfAnalysisResult
    {
        public PdfDocumentInfo DocumentInfo { get; set; }

        public List<PdfPageInfo> Pages { get; set; }

        public PdfValidationStatus ValidationStatus { get; set; }
    }
}