using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Text;
using System.Text.Json;

namespace TextExtractor.Services
{
    public class TrOCRService : IDisposable
    {
        private readonly InferenceSession _session;
        private readonly bool _isModelLoaded;
        private readonly string _modelPath;
        
        // TrOCR specific constants
        private const int IMAGE_SIZE = 384;
        private const int PATCH_SIZE = 16;
        private const int NUM_PATCHES = (IMAGE_SIZE / PATCH_SIZE) * (IMAGE_SIZE / PATCH_SIZE);

        public TrOCRService()
        {
            _modelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "trocr");
            _isModelLoaded = false;
            
            try
            {
                var modelFile = Path.Combine(_modelPath, "model.onnx");
                if (File.Exists(modelFile))
                {
                    _session = new InferenceSession(modelFile);
                    _isModelLoaded = true;
                    Console.WriteLine("TrOCR model loaded successfully");
                }
                else
                {
                    Console.WriteLine($"TrOCR model not found at: {modelFile}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load TrOCR model: {ex.Message}");
            }
        }

        public async Task<string> ExtractTextFromImageAsync(string imagePath)
        {
            if (!_isModelLoaded)
            {
                return await Task.FromResult("TrOCR model not loaded. Please download the model to the Models/trocr directory.");
            }

            try
            {
                // Preprocess image for TrOCR
                var inputTensor = await PreprocessImageForTrOCRAsync(imagePath);
                
                // Run inference
                var results = await RunTrOCRInferenceAsync(inputTensor);
                
                // Decode results
                return DecodeTrOCRResults(results);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during TrOCR inference: {ex.Message}", ex);
            }
        }

        private async Task<Tensor<float>> PreprocessImageForTrOCRAsync(string imagePath)
        {
            return await Task.Run(() =>
            {
                using var image = Image.FromFile(imagePath);
                
                // Resize image to TrOCR input size
                var targetSize = new Size(IMAGE_SIZE, IMAGE_SIZE);
                using var resizedImage = ResizeImage(image, targetSize);
                
                // Convert to RGB
                using var rgbImage = new Bitmap(resizedImage);
                
                // Create tensor for TrOCR input
                var tensor = new DenseTensor<float>(new int[] { 1, 3, IMAGE_SIZE, IMAGE_SIZE });
                
                for (int y = 0; y < IMAGE_SIZE; y++)
                {
                    for (int x = 0; x < IMAGE_SIZE; x++)
                    {
                        var pixel = rgbImage.GetPixel(x, y);
                        
                        // TrOCR uses ImageNet normalization
                        tensor[0, 0, y, x] = (pixel.R / 255.0f - 0.485f) / 0.229f; // Red channel
                        tensor[0, 1, y, x] = (pixel.G / 255.0f - 0.456f) / 0.224f; // Green channel
                        tensor[0, 2, y, x] = (pixel.B / 255.0f - 0.406f) / 0.225f; // Blue channel
                    }
                }
                
                return tensor;
            });
        }

        private async Task<IDisposableReadOnlyCollection<DisposableNamedOnnxValue>> RunTrOCRInferenceAsync(Tensor<float> inputTensor)
        {
            return await Task.Run(() =>
            {
                var inputs = new List<NamedOnnxValue>
                {
                    NamedOnnxValue.CreateFromTensor("pixel_values", inputTensor)
                };
                
                return _session.Run(inputs);
            });
        }

        private string DecodeTrOCRResults(IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results)
        {
            try
            {
                // Get the logits output
                var logitsOutput = results.FirstOrDefault(r => r.Name == "logits");
                if (logitsOutput == null)
                {
                    return "No logits output found from model";
                }

                var logits = logitsOutput.AsTensor<float>();
                
                // Get the predicted token IDs (argmax along the last dimension)
                var predictedIds = new List<int>();
                for (int i = 0; i < logits.Dimensions[1]; i++) // sequence length
                {
                    var maxIndex = 0;
                    var maxValue = float.MinValue;
                    
                    for (int j = 0; j < logits.Dimensions[2]; j++) // vocab size
                    {
                        var value = logits[0, i, j];
                        if (value > maxValue)
                        {
                            maxValue = value;
                            maxIndex = j;
                        }
                    }
                    
                    predictedIds.Add(maxIndex);
                }
                
                // Convert token IDs to text (this is a simplified version)
                // In a real implementation, you'd need the actual vocabulary mapping
                return DecodeTokens(predictedIds);
            }
            catch (Exception ex)
            {
                return $"Error decoding results: {ex.Message}";
            }
        }

        private string DecodeTokens(List<int> tokenIds)
        {
            // This is a placeholder - you'll need the actual vocabulary from the model
            // For now, we'll return a simple representation
            var sb = new StringBuilder();
            
            foreach (var tokenId in tokenIds)
            {
                if (tokenId == 0) // End of sequence token
                    break;
                    
                // Simple character mapping (this should be replaced with actual vocabulary)
                if (tokenId >= 3 && tokenId <= 28) // Assuming tokens 3-28 are lowercase letters
                {
                    sb.Append((char)('a' + tokenId - 3));
                }
                else if (tokenId >= 29 && tokenId <= 54) // Assuming tokens 29-54 are uppercase letters
                {
                    sb.Append((char)('A' + tokenId - 29));
                }
                else if (tokenId >= 55 && tokenId <= 64) // Assuming tokens 55-64 are digits
                {
                    sb.Append((char)('0' + tokenId - 55));
                }
                else if (tokenId == 2) // Space token
                {
                    sb.Append(' ');
                }
            }
            
            return sb.ToString().Trim();
        }

        private static Bitmap ResizeImage(Image image, Size size)
        {
            var destRect = new Rectangle(0, 0, size.Width, size.Height);
            var destImage = new Bitmap(size.Width, size.Height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                using (var wrapMode = new ImageAttributes())
                {
                    wrapMode.SetWrapMode(WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        public async Task<bool> DownloadTrOCRModelAsync()
        {
            try
            {
                Directory.CreateDirectory(_modelPath);
                
                // Instructions for downloading TrOCR model
                var instructions = @"
To use TrOCR model, please:

1. Visit: https://huggingface.co/microsoft/trocr-base-handwritten
2. Download the model files (model.onnx, config.json, tokenizer.json)
3. Place them in the Models/trocr directory
4. Restart the application

Alternatively, you can use the Hugging Face CLI:
huggingface-cli download microsoft/trocr-base-handwritten --local-dir Models/trocr
";
                
                Console.WriteLine(instructions);
                return await Task.FromResult(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error setting up TrOCR model: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _session?.Dispose();
        }
    }
} 