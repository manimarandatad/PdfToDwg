using PdfToDwg.Domain.Models;

namespace PdfToDwg.Application.Interfaces
{
    public interface IPdfValidator
    {
        Task<PdfAnalysisResult> ValidateAsync(string filePath);
    }
}