# Image to Text Converter with Hugging Face Models

This application provides text extraction capabilities from various file formats (PDF, DOCX, images) using multiple OCR engines including Hugging Face trained models.

## Features

- **Multiple OCR Engines**: 
  - TrOCR (Transformer OCR) - Best for handwritten text
  - General Hugging Face models
  - Tesseract OCR (fallback)
- **Document Support**: PDF, DOCX, PNG, JPG, JPEG, BMP, TIFF, GIF
- **REST API**: Easy integration with web applications
- **Model Management**: Download and manage Hugging Face models through API

## Setup

### Prerequisites

- .NET 6.0 or later
- Windows 10/11 (for System.Drawing.Common)

### Installation

1. Clone the repository
2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the application:
   ```bash
   dotnet build
   ```

4. Run the application:
   ```bash
   dotnet run
   ```

The application will be available at `https://localhost:7000` (or the port shown in the console).

## Model Setup

### Option 1: Automatic Download (Recommended)

The application provides API endpoints to download Hugging Face models automatically:

1. **Check model status**:
   ```bash
   GET /api/TextExtraction/model-status
   ```

2. **Download TrOCR model** (for handwritten text):
   ```bash
   POST /api/TextExtraction/download-trocr-model
   ```

3. **Download EasyOCR model** (for printed text):
   ```bash
   POST /api/TextExtraction/download-easyocr-model
   ```

### Option 2: Manual Download

1. Create a `Models` directory in your application root
2. Download models from Hugging Face:
   - **TrOCR**: https://huggingface.co/microsoft/trocr-base-handwritten
   - **EasyOCR**: https://huggingface.co/microsoft/trocr-base-printed

3. Extract the model files to:
   ```
   Models/
   ├── trocr/
   │   ├── model.onnx
   │   ├── config.json
   │   └── tokenizer.json
   └── easyocr/
       ├── model.onnx
       └── config.json
   ```

## API Usage

### Extract Text from File

```bash
POST /api/TextExtraction/extract
Content-Type: multipart/form-data

# Upload a file (PDF, DOCX, or image)
```

**Response:**
```json
{
  "success": true,
  "fileName": "document.pdf",
  "fileSize": 1024000,
  "fileType": ".pdf",
  "extractedText": "Extracted text content...",
  "timestamp": "2024-01-01T12:00:00Z"
}
```

### Get Supported Formats

```bash
GET /api/TextExtraction/supported-formats
```

**Response:**
```json
{
  "images": [".png", ".jpg", ".jpeg", ".bmp", ".tiff", ".gif"],
  "documents": [".pdf", ".docx"],
  "maxFileSize": "10MB"
}
```

### Get Model Status

```bash
GET /api/TextExtraction/model-status
```

**Response:**
```json
{
  "TrOCR": {
    "Available": true,
    "Path": "C:\\app\\Models\\trocr"
  },
  "EasyOCR": {
    "Available": false,
    "Path": "C:\\app\\Models\\easyocr"
  },
  "Tesseract": {
    "Available": true,
    "Path": "C:\\app\\tessdata"
  }
}
```

## OCR Engine Priority

The application uses the following priority order for text extraction:

1. **TrOCR** - Best for handwritten text recognition
2. **General Hugging Face Model** - Good for printed text
3. **Tesseract** - Fallback OCR engine

## Configuration

### Model Paths

Models are stored in the following directories:
- `Models/trocr/` - TrOCR model files
- `Models/easyocr/` - EasyOCR model files
- `tessdata/` - Tesseract language data

### File Size Limits

- Maximum file size: 10MB
- Supported image formats: PNG, JPG, JPEG, BMP, TIFF, GIF
- Supported document formats: PDF, DOCX

## Troubleshooting

### Model Not Loading

1. Check if model files exist in the correct directories
2. Verify file permissions
3. Check console output for error messages

### Poor OCR Results

1. Ensure images are clear and well-lit
2. Use TrOCR for handwritten text
3. Use EasyOCR for printed text
4. Check if Tesseract language data is installed

### Performance Issues

1. Large models may require more memory
2. Consider using smaller models for faster processing
3. Process images in batches for better performance

## Development

### Adding New Models

1. Create a new service class implementing the model interface
2. Add model files to the `Models` directory
3. Register the service in `Program.cs`
4. Update the extraction logic in `TextExtractionService`

### Custom Model Training

1. Train your model using Hugging Face Transformers
2. Export to ONNX format
3. Add the model files to the appropriate directory
4. Update the preprocessing and postprocessing logic

## License

This project is licensed under the MIT License.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## Support

For issues and questions:
1. Check the troubleshooting section
2. Review the console output for error messages
3. Create an issue on GitHub with detailed information 