using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Newtonsoft.Json;
using System.Text;

namespace TextExtractor.Services
{
    public class HuggingFaceModelService : IDisposable
    {
        private readonly InferenceSession _session;
        private readonly string _modelPath;
        private readonly bool _isModelLoaded;

        public HuggingFaceModelService()
        {
            _modelPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models");
            _isModelLoaded = false;
            
            // Initialize with a placeholder - you'll need to download your preferred model
            try
            {
                var modelFile = Path.Combine(_modelPath, "model.onnx");
                if (File.Exists(modelFile))
                {
                    _session = new InferenceSession(modelFile);
                    _isModelLoaded = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load model: {ex.Message}");
            }
        }

        public async Task<string> ExtractTextFromImageAsync(string imagePath)
        {
            if (!_isModelLoaded)
            {
                return await Task.FromResult("Hugging Face model not loaded. Please ensure the model file is available in the Models directory.");
            }

            try
            {
                // Load and preprocess the image
                var inputTensor = await PreprocessImageAsync(imagePath);
                
                // Run inference
                var results = await RunInferenceAsync(inputTensor);
                
                // Post-process results
                return PostprocessResults(results);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error during model inference: {ex.Message}", ex);
            }
        }

        private async Task<Tensor<float>> PreprocessImageAsync(string imagePath)
        {
            return await Task.Run(() =>
            {
                using var image = Image.FromFile(imagePath);
                
                // Resize image to model input size (typically 224x224 or 512x512)
                var targetSize = new Size(224, 224);
                using var resizedImage = ResizeImage(image, targetSize);
                
                // Convert to RGB if needed
                using var rgbImage = new Bitmap(resizedImage);
                
                // Convert to tensor
                var tensor = new DenseTensor<float>(new int[] { 1, 3, targetSize.Height, targetSize.Width });
                
                for (int y = 0; y < targetSize.Height; y++)
                {
                    for (int x = 0; x < targetSize.Width; x++)
                    {
                        var pixel = rgbImage.GetPixel(x, y);
                        
                        // Normalize pixel values to [0, 1] range
                        tensor[0, 0, y, x] = pixel.R / 255.0f; // Red channel
                        tensor[0, 1, y, x] = pixel.G / 255.0f; // Green channel
                        tensor[0, 2, y, x] = pixel.B / 255.0f; // Blue channel
                    }
                }
                
                return tensor;
            });
        }

        private async Task<IDisposableReadOnlyCollection<DisposableNamedOnnxValue>> RunInferenceAsync(Tensor<float> inputTensor)
        {
            return await Task.Run(() =>
            {
                var inputs = new List<NamedOnnxValue>
                {
                    NamedOnnxValue.CreateFromTensor("input", inputTensor)
                };
                
                return _session.Run(inputs);
            });
        }

        private string PostprocessResults(IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results)
        {
            // This is a placeholder - you'll need to implement based on your specific model
            // For OCR models, this typically involves:
            // 1. Getting the output tensor
            // 2. Applying softmax if needed
            // 3. Converting indices to characters
            // 4. Decoding the sequence
            
            var output = results.FirstOrDefault();
            if (output != null)
            {
                var tensor = output.AsTensor<float>();
                // Process the tensor based on your model's output format
                return "Text extracted using Hugging Face model (post-processing needed for specific model)";
            }
            
            return "No output from model";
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

        public async Task<bool> DownloadModelAsync(string modelName = "microsoft/trocr-base-handwritten")
        {
            try
            {
                // Create models directory if it doesn't exist
                Directory.CreateDirectory(_modelPath);
                
                // This is a placeholder - you'll need to implement actual model downloading
                // You can use Hugging Face's API or download manually
                Console.WriteLine($"Model download not implemented. Please manually download {modelName} to {_modelPath}");
                
                return await Task.FromResult(false);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading model: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            _session?.Dispose();
        }
    }
} 