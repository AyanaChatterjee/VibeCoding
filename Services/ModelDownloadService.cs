using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace TextExtractor.Services
{
    public class ModelDownloadService
    {
        private readonly HttpClient _httpClient;
        private readonly string _modelsDirectory;

        public ModelDownloadService()
        {
            _httpClient = new HttpClient();
            _modelsDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models");
        }

        public async Task<bool> DownloadTrOCRModelAsync()
        {
            try
            {
                var trocrDirectory = Path.Combine(_modelsDirectory, "trocr");
                Directory.CreateDirectory(trocrDirectory);

                // TrOCR model files to download
                var modelFiles = new[]
                {
                    "https://huggingface.co/microsoft/trocr-base-handwritten/resolve/main/model.onnx",
                    "https://huggingface.co/microsoft/trocr-base-handwritten/resolve/main/config.json",
                    "https://huggingface.co/microsoft/trocr-base-handwritten/resolve/main/tokenizer.json"
                };

                var fileNames = new[] { "model.onnx", "config.json", "tokenizer.json" };

                for (int i = 0; i < modelFiles.Length; i++)
                {
                    var filePath = Path.Combine(trocrDirectory, fileNames[i]);
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine($"Downloading {fileNames[i]}...");
                        await DownloadFileAsync(modelFiles[i], filePath);
                    }
                    else
                    {
                        Console.WriteLine($"{fileNames[i]} already exists.");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading TrOCR model: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DownloadEasyOCRModelAsync()
        {
            try
            {
                var easyocrDirectory = Path.Combine(_modelsDirectory, "easyocr");
                Directory.CreateDirectory(easyocrDirectory);

                // EasyOCR model files (simplified version)
                var modelFiles = new[]
                {
                    "https://huggingface.co/microsoft/trocr-base-printed/resolve/main/model.onnx",
                    "https://huggingface.co/microsoft/trocr-base-printed/resolve/main/config.json"
                };

                var fileNames = new[] { "model.onnx", "config.json" };

                for (int i = 0; i < modelFiles.Length; i++)
                {
                    var filePath = Path.Combine(easyocrDirectory, fileNames[i]);
                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine($"Downloading {fileNames[i]}...");
                        await DownloadFileAsync(modelFiles[i], filePath);
                    }
                    else
                    {
                        Console.WriteLine($"{fileNames[i]} already exists.");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading EasyOCR model: {ex.Message}");
                return false;
            }
        }

        private async Task DownloadFileAsync(string url, string filePath)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await response.Content.CopyToAsync(fileStream);
                
                Console.WriteLine($"Successfully downloaded: {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to download {Path.GetFileName(filePath)}: {ex.Message}");
                throw;
            }
        }

        public async Task<string> GetModelStatusAsync()
        {
            var status = new
            {
                TrOCR = new
                {
                    Available = File.Exists(Path.Combine(_modelsDirectory, "trocr", "model.onnx")),
                    Path = Path.Combine(_modelsDirectory, "trocr")
                },
                EasyOCR = new
                {
                    Available = File.Exists(Path.Combine(_modelsDirectory, "easyocr", "model.onnx")),
                    Path = Path.Combine(_modelsDirectory, "easyocr")
                },
                Tesseract = new
                {
                    Available = Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata")),
                    Path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata")
                }
            };

            return JsonSerializer.Serialize(status, new JsonSerializerOptions { WriteIndented = true });
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
} 