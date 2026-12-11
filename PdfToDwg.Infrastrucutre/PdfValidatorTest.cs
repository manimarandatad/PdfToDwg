
using System;
using System.IO;
using PdfToDwg.Infrastructure.PdfValidation;

namespace PdfToDwg.Infrastructure
{
    public class PdfValidatorTest
    {
        public static void RunTests()
        {
            PdfValidator validator = new PdfValidator();

            // Test 1: Genuine PDF file
            string pdfPath = @"C:\TestFiles\sample.pdf";

            // Test 2: Image renamed as PDF
            string imagePath = @"C:\TestFiles\image.pdf";

            // Test 3: File does not exist
            string missingPath = @"C:\TestFiles\missing.pdf";

            TestFile(validator, pdfPath);
            TestFile(validator, imagePath);
            TestFile(validator, missingPath);
        }

        private static void TestFile(PdfValidator validator, string path)
        {
            try
            {
                validator.ValidateAsync(path);

                Console.WriteLine(path + " : Passed");
            }
            catch (Exception ex)
            {
                Console.WriteLine(path + " : " + ex.Message);
            }
        }
    }
}
