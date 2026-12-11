using PdfToDwg.Domain.Enums;

namespace PdfToDwg.Domain.Models
{
    public class PdfPageInfo
    {
        public int PageNumber { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }

        public bool ContainsText { get; set; }

        public bool ContainsImages { get; set; }

        public bool ContainsVectorGraphics { get; set; }

        public PdfPageType PageType { get; set; }
    }
}