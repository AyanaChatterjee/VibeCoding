# PowerShell script to set up Hugging Face models for Text Extractor
# Run this script as Administrator if needed

Write-Host "Setting up Hugging Face models for Text Extractor..." -ForegroundColor Green

# Create Models directory
$modelsDir = "Models"
if (!(Test-Path $modelsDir)) {
    New-Item -ItemType Directory -Path $modelsDir
    Write-Host "Created Models directory" -ForegroundColor Yellow
}

# Create subdirectories
$trocrDir = "Models\trocr"
$easyocrDir = "Models\easyocr"

if (!(Test-Path $trocrDir)) {
    New-Item -ItemType Directory -Path $trocrDir
    Write-Host "Created TrOCR directory" -ForegroundColor Yellow
}

if (!(Test-Path $easyocrDir)) {
    New-Item -ItemType Directory -Path $easyocrDir
    Write-Host "Created EasyOCR directory" -ForegroundColor Yellow
}

Write-Host "`nModel directories created successfully!" -ForegroundColor Green
Write-Host "`nNext steps:" -ForegroundColor Cyan
Write-Host "1. Start the application: dotnet run" -ForegroundColor White
Write-Host "2. Check model status: GET /api/TextExtraction/model-status" -ForegroundColor White
Write-Host "3. Download TrOCR model: POST /api/TextExtraction/download-trocr-model" -ForegroundColor White
Write-Host "4. Download EasyOCR model: POST /api/TextExtraction/download-easyocr-model" -ForegroundColor White
Write-Host "`nOr manually download models from:" -ForegroundColor Cyan
Write-Host "- TrOCR: https://huggingface.co/microsoft/trocr-base-handwritten" -ForegroundColor White
Write-Host "- EasyOCR: https://huggingface.co/microsoft/trocr-base-printed" -ForegroundColor White
Write-Host "`nPlace the model files in the appropriate subdirectories." -ForegroundColor Yellow 