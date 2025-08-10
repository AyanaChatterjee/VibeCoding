class TextExtractor {
    constructor() {
        this.initializeElements();
        this.attachEventListeners();
        this.currentFile = null;
        this.extractedText = '';
        this.isProcessing = false;
    }

    initializeElements() {
        this.uploadArea = document.getElementById('uploadArea');
        this.fileInput = document.getElementById('fileInput');
        this.progressContainer = document.getElementById('progressContainer');
        this.progressFill = document.getElementById('progressFill');
        this.progressText = document.getElementById('progressText');
        this.resultsSection = document.getElementById('resultsSection');
        this.errorSection = document.getElementById('errorSection');
        this.fileInfo = document.getElementById('fileInfo');
        this.fileName = document.getElementById('fileName');
        this.fileMeta = document.getElementById('fileMeta');
        this.textContent = document.getElementById('textContent');
        this.textStats = document.getElementById('textStats');
        this.downloadBtn = document.getElementById('downloadBtn');
        this.copyBtn = document.getElementById('copyBtn');
        this.tryAgainBtn = document.getElementById('tryAgainBtn');
        this.errorMessage = document.getElementById('errorMessage');
    }

    attachEventListeners() {
        // File input change
        this.fileInput.addEventListener('change', (e) => {
            this.handleFile(e.target.files[0]);
        });

        // Upload area click
        this.uploadArea.addEventListener('click', () => {
            if (!this.isProcessing) {
                this.fileInput.click();
            }
        });

        // Keyboard navigation for upload area
        this.uploadArea.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                if (!this.isProcessing) {
                    this.fileInput.click();
                }
            }
        });

        // Drag and drop
        this.uploadArea.addEventListener('dragover', (e) => {
            e.preventDefault();
            if (!this.isProcessing) {
                this.uploadArea.classList.add('dragover');
            }
        });

        this.uploadArea.addEventListener('dragleave', (e) => {
            e.preventDefault();
            this.uploadArea.classList.remove('dragover');
        });

        this.uploadArea.addEventListener('drop', (e) => {
            e.preventDefault();
            this.uploadArea.classList.remove('dragover');
            if (!this.isProcessing) {
                this.handleFile(e.dataTransfer.files[0]);
            }
        });

        // Button clicks with loading states
        this.downloadBtn.addEventListener('click', () => {
            if (!this.isProcessing) {
                this.downloadText();
            }
        });

        this.copyBtn.addEventListener('click', () => {
            if (!this.isProcessing) {
                this.copyText();
            }
        });

        this.tryAgainBtn.addEventListener('click', () => {
            if (!this.isProcessing) {
                this.resetForm();
            }
        });

        // Keyboard shortcuts
        document.addEventListener('keydown', (e) => {
            if (e.ctrlKey || e.metaKey) {
                switch (e.key) {
                    case 'c':
                        if (this.extractedText && !this.isProcessing) {
                            e.preventDefault();
                            this.copyText();
                        }
                        break;
                    case 's':
                        if (this.extractedText && !this.isProcessing) {
                            e.preventDefault();
                            this.downloadText();
                        }
                        break;
                }
            }
        });

        // Focus management for accessibility
        this.uploadArea.addEventListener('focus', () => {
            this.uploadArea.setAttribute('aria-pressed', 'false');
        });

        this.uploadArea.addEventListener('blur', () => {
            this.uploadArea.setAttribute('aria-pressed', 'false');
        });
    }

    handleFile(file) {
        if (!file) return;

        // Validate file
        const validationResult = this.validateFile(file);
        if (!validationResult.valid) {
            this.showError(validationResult.message);
            return;
        }

        this.currentFile = file;
        this.isProcessing = true;
        this.hideAllSections();
        this.showProgress();
        this.updateProgress(0, 'Preparing file...');

        // Simulate upload progress
        this.simulateProgress()
            .then(() => this.uploadFile(file))
            .catch(error => {
                console.error('Upload error:', error);
                this.showError('Failed to upload file. Please try again.');
            })
            .finally(() => {
                this.isProcessing = false;
                this.hideProgress();
            });
    }

    validateFile(file) {
        const maxSize = 10 * 1024 * 1024; // 10MB
        const allowedTypes = [
            'application/pdf',
            'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
            'image/png',
            'image/jpeg',
            'image/jpg',
            'image/bmp',
            'image/tiff',
            'image/gif'
        ];

        if (file.size > maxSize) {
            return { valid: false, message: 'File size exceeds 10MB limit.' };
        }

        if (!allowedTypes.includes(file.type)) {
            return { valid: false, message: 'File type not supported. Please upload PDF, DOCX, or image files.' };
        }

        return { valid: true };
    }

    async simulateProgress() {
        const steps = [
            { progress: 10, text: 'Analyzing file...' },
            { progress: 30, text: 'Processing content...' },
            { progress: 60, text: 'Extracting text...' },
            { progress: 90, text: 'Finalizing...' }
        ];

        for (const step of steps) {
            await new Promise(resolve => setTimeout(resolve, 500));
            this.updateProgress(step.progress, step.text);
        }
    }

    async uploadFile(file) {
        const formData = new FormData();
        formData.append('file', file);

        try {
            const response = await fetch('/api/TextExtraction/extract', {
                method: 'POST',
                body: formData
            });

            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }

            const result = await response.json();
            this.updateProgress(100, 'Complete!');
            
            setTimeout(() => {
                this.showResults(result);
            }, 500);

        } catch (error) {
            console.error('Upload failed:', error);
            throw error;
        }
    }

    showProgress() {
        this.progressContainer.style.display = 'block';
        this.progressContainer.classList.add('fade-in');
        this.uploadArea.classList.add('loading');
    }

    hideProgress() {
        this.progressContainer.style.display = 'none';
        this.uploadArea.classList.remove('loading');
    }

    updateProgress(percentage, text) {
        this.progressFill.style.width = `${percentage}%`;
        this.progressText.textContent = text;
    }

    showResults(result) {
        this.extractedText = result.extractedText || 'No text could be extracted from this file.';
        
        // Update file info
        this.fileName.textContent = result.fileName || this.currentFile.name;
        this.fileMeta.textContent = `${this.formatFileSize(result.fileSize || this.currentFile.size)} • ${result.fileType || this.currentFile.type}`;
        
        // Update text content
        this.textContent.textContent = this.extractedText;
        
        // Update stats
        const wordCount = this.extractedText.trim().split(/\s+/).length;
        const charCount = this.extractedText.length;
        this.textStats.textContent = `${wordCount} words • ${charCount} characters`;
        
        // Show results with animation
        this.resultsSection.style.display = 'block';
        this.resultsSection.classList.add('fade-in');
        
        // Focus on results for accessibility
        this.resultsSection.focus();
    }

    showError(message) {
        this.errorMessage.textContent = message;
        this.errorSection.style.display = 'block';
        this.errorSection.classList.add('fade-in');
        
        // Focus on error section for accessibility
        this.errorSection.focus();
    }

    hideAllSections() {
        this.resultsSection.style.display = 'none';
        this.errorSection.style.display = 'none';
        this.resultsSection.classList.remove('fade-in');
        this.errorSection.classList.remove('fade-in');
    }

    resetForm() {
        this.currentFile = null;
        this.extractedText = '';
        this.fileInput.value = '';
        this.hideAllSections();
        this.uploadArea.classList.remove('dragover');
        
        // Focus back to upload area
        this.uploadArea.focus();
    }

    downloadText() {
        if (!this.extractedText) return;

        const blob = new Blob([this.extractedText], { type: 'text/plain' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `${this.currentFile.name.replace(/\.[^/.]+$/, '')}_extracted.txt`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);

        // Show success feedback
        this.showNotification('Text downloaded successfully!', 'success');
    }

    async copyText() {
        if (!this.extractedText) return;

        try {
            await navigator.clipboard.writeText(this.extractedText);
            this.showCopyNotification();
        } catch (err) {
            // Fallback for older browsers
            const textArea = document.createElement('textarea');
            textArea.value = this.extractedText;
            document.body.appendChild(textArea);
            textArea.select();
            document.execCommand('copy');
            document.body.removeChild(textArea);
            this.showCopyNotification();
        }
    }

    showCopyNotification() {
        const notification = document.createElement('div');
        notification.className = 'copy-notification';
        notification.textContent = 'Text copied to clipboard!';
        notification.setAttribute('role', 'alert');
        notification.setAttribute('aria-live', 'polite');
        
        document.body.appendChild(notification);
        
        setTimeout(() => {
            notification.remove();
        }, 3000);
    }

    showNotification(message, type = 'info') {
        const notification = document.createElement('div');
        notification.className = `notification notification-${type}`;
        notification.textContent = message;
        notification.setAttribute('role', 'alert');
        notification.setAttribute('aria-live', 'polite');
        
        document.body.appendChild(notification);
        
        setTimeout(() => {
            notification.remove();
        }, 3000);
    }

    formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
    }
}

// Initialize the application
document.addEventListener('DOMContentLoaded', () => {
    new TextExtractor();
});