using Microsoft.AspNetCore.Mvc;
using TextExtractor.Services;
using Newtonsoft.Json;

namespace TextExtractor.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TextExtractionController : ControllerBase
    {
        private readonly TextExtractionService _textExtractionService;
        private readonly IWebHostEnvironment _environment;
        private readonly ModelDownloadService _modelDownloadService;

        public TextExtractionController(TextExtractionService textExtractionService, IWebHostEnvironment environment, ModelDownloadService modelDownloadService)
        {
            _textExtractionService = textExtractionService;
            _environment = environment;
            _modelDownloadService = modelDownloadService;
        }

        [HttpPost("extract")]
        public async Task<IActionResult> ExtractText(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file provided or file is empty." });
            }

            // Check file size (limit to 10MB)
            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest(new { error = "File size exceeds 10MB limit." });
            }

            // Check file type
            var allowedExtensions = new[] { ".pdf", ".docx", ".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest(new { error = $"File type '{fileExtension}' is not supported. Supported types: {string.Join(", ", allowedExtensions)}" });
            }

            try
            {
                // Create temporary file
                var uploadsFolder = Path.Combine(_environment.ContentRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save uploaded file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Extract text
                var extractedText = await _textExtractionService.ExtractTextAsync(filePath);

                // Clean up temporary file
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                return Ok(new
                {
                    success = true,
                    fileName = file.FileName,
                    fileSize = file.Length,
                    fileType = fileExtension,
                    extractedText = extractedText,
                    timestamp = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error processing file: {ex.Message}" });
            }
        }

        [HttpGet("supported-formats")]
        public IActionResult GetSupportedFormats()
        {
            var formats = new
            {
                images = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".gif" },
                documents = new[] { ".pdf", ".docx" },
                maxFileSize = "10MB"
            };

            return Ok(formats);
        }

        [HttpGet("model-status")]
        public async Task<IActionResult> GetModelStatus()
        {
            try
            {
                var status = await _modelDownloadService.GetModelStatusAsync();
                return Ok(JsonConvert.DeserializeObject(status));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error getting model status: {ex.Message}" });
            }
        }

        [HttpPost("download-trocr-model")]
        public async Task<IActionResult> DownloadTrOCRModel()
        {
            try
            {
                var success = await _modelDownloadService.DownloadTrOCRModelAsync();
                if (success)
                {
                    return Ok(new { message = "TrOCR model downloaded successfully" });
                }
                else
                {
                    return StatusCode(500, new { error = "Failed to download TrOCR model" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error downloading TrOCR model: {ex.Message}" });
            }
        }

        [HttpPost("download-easyocr-model")]
        public async Task<IActionResult> DownloadEasyOCRModel()
        {
            try
            {
                var success = await _modelDownloadService.DownloadEasyOCRModelAsync();
                if (success)
                {
                    return Ok(new { message = "EasyOCR model downloaded successfully" });
                }
                else
                {
                    return StatusCode(500, new { error = "Failed to download EasyOCR model" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Error downloading EasyOCR model: {ex.Message}" });
            }
        }
    }
}