using System;
using System.IO;
using System.Drawing;
using System.Threading.Tasks;
using Tesseract;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using Path = System.IO.Path;



namespace TextExtractor.Services
{
        public class TextExtractionService
    {
        private readonly string _tesseractDataPath;
        private readonly TrOCRService _trOCRService;
        private readonly HuggingFaceModelService _huggingFaceService;

        public TextExtractionService()
        {
            // Set up Tesseract data path - you might need to adjust this based on your installation
            _tesseractDataPath = @"./tessdata";
            
            // Initialize Hugging Face services
            _trOCRService = new TrOCRService();
            _huggingFaceService = new HuggingFaceModelService();
        }



        public async Task<string> ExtractTextAsync(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");



            var extension = Path.GetExtension(filePath).ToLowerInvariant();

            switch (extension)
            {
                case ".pdf":
                    return await ExtractFromPdf(filePath);
                case ".docx":
                    return await ExtractFromDocx(filePath);
                case ".doc":
                    throw new NotSupportedException("Legacy .doc format not supported. Please convert to .docx");
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".bmp":
                case ".tiff":
                case ".gif":
                    return await ExtractFromImage(filePath);
                default:
                    throw new NotSupportedException($"File type '{extension}' is not supported");
            }
        }



        private async Task<string> ExtractFromPdf(string filePath)
        {
            return await Task.Run(() =>
            {
                var text = new StringBuilder();

                try
                {
                    using var reader = new PdfReader(filePath);
                    for (int page = 1; page <= reader.NumberOfPages; page++)
                    {
                        var pageText = PdfTextExtractor.GetTextFromPage(reader, page);
                        text.AppendLine(pageText);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error extracting text from PDF: {ex.Message}", ex);
                }

                return text.ToString();
            });
        }



        private async Task<string> ExtractFromDocx(string filePath)
        {
            return await Task.Run(() =>
            {
                var text = new StringBuilder();

                try
                {
                    using var doc = WordprocessingDocument.Open(filePath, false);
                    var body = doc.MainDocumentPart?.Document?.Body;

                    if (body != null)
                    {
                        foreach (var paragraph in body.Elements<Paragraph>())
                        {
                            text.AppendLine(paragraph.InnerText);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error extracting text from Word document: {ex.Message}", ex);
                }

                return text.ToString();
            });
        }



                private async Task<string> ExtractFromImage(string filePath)
        {
            try
            {
                // Try TrOCR first (better for handwritten text)
                var trOCRResult = await _trOCRService.ExtractTextFromImageAsync(filePath);
                
                // If TrOCR is not available or returns placeholder, try general Hugging Face model
                if (trOCRResult.Contains("not loaded") || trOCRResult.Contains("placeholder"))
                {
                    var huggingFaceResult = await _huggingFaceService.ExtractTextFromImageAsync(filePath);
                    
                    // If both models are not available, fall back to Tesseract
                    if (huggingFaceResult.Contains("not loaded") || huggingFaceResult.Contains("placeholder"))
                    {
                        return await ExtractFromImageWithTesseract(filePath);
                    }
                    
                    return huggingFaceResult;
                }
                
                return trOCRResult;
            }
            catch (Exception ex)
            {
                // Fallback to Tesseract if Hugging Face models fail
                try
                {
                    return await ExtractFromImageWithTesseract(filePath);
                }
                catch (Exception tesseractEx)
                {
                    throw new Exception($"Error extracting text from image: {ex.Message}. Tesseract fallback also failed: {tesseractEx.Message}", ex);
                }
            }
        }

        private async Task<string> ExtractFromImageWithTesseract(string filePath)
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Check if Tesseract data is available
                    if (!Directory.Exists(_tesseractDataPath))
                    {
                        return "Tesseract data not found. Please install Tesseract and download language data files.";
                    }

                    using var engine = new TesseractEngine(_tesseractDataPath, "eng", EngineMode.Default);
                    using var image = Pix.LoadFromFile(filePath);
                    using var page = engine.Process(image);
                    
                    return page.GetText();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error extracting text from image with Tesseract: {ex.Message}", ex);
                }
            });
        }
    }
}