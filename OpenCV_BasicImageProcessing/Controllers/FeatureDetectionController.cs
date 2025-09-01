using Microsoft.AspNetCore.Mvc;
using OpenCV_BasicImageProcessing.Models;
using OpenCV_BasicImageProcessing.Services;

namespace OpenCV_BasicImageProcessing.Controllers
{
    public class FeatureDetectionController: Controller
    {
        private readonly IFileRepository _fileRepository;
        private readonly IImageProcessor _imageProcessor;
        private readonly string _outputDir;

        public FeatureDetectionController(IFileRepository fileRepository, IImageProcessor imageProcessor, IWebHostEnvironment env)
        {
            _fileRepository = fileRepository;
            _imageProcessor = imageProcessor;
            _outputDir = Path.Combine(env.WebRootPath, "output");
            if (!Directory.Exists(_outputDir))
            {
                Directory.CreateDirectory(_outputDir);
            }
        }

        public IActionResult Index()
        {
            return View(new FeatureProcessingModel());
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile image, FeatureProcessingModel model)
        {
            Console.WriteLine($"[FeatureController.Upload] Action called. File: {image?.FileName}, Size: {image?.Length}, MaxFeatures: {model.MaxFeatures}");
            if (image == null || image.Length == 0)
            {
                ViewBag.Error = "Please upload a valid image.";
                Console.WriteLine("[FeatureController.Upload] Error: No file uploaded");
                return View("Index", new FeatureProcessingModel());
            }

            try
            {
                string[] validImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };
                string extension = Path.GetExtension(image.FileName).ToLower();
                if (!validImageExtensions.Contains(extension))
                {
                    ViewBag.Error = "Please upload a valid image (JPG, PNG, BMP).";
                    Console.WriteLine($"[FeatureController.Upload] Error: Invalid file extension {extension}");
                    return View("Index", model);
                }

                string inputPath = await _fileRepository.SaveFileAsync(image, _outputDir);
                Console.WriteLine($"[FeatureController.Upload] File saved to {inputPath}");
                model.ProcessedImages = await _imageProcessor.ProcessImageAsync(inputPath, Path.GetFileName(inputPath), new ProcessingParameters
                {
                    MaxFeatures = model.MaxFeatures
                }, ProcessingStrategyType.FeatureDetection);

                Console.WriteLine($"[FeatureController.Upload] Processed images: {string.Join(", ", model.ProcessedImages.Keys)}");
                _fileRepository.DeleteFile(inputPath);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error processing file: {ex.Message}";
                Console.WriteLine($"[FeatureController.Upload] Error: {ex.Message}");
            }

            return View("Index", model);
        }

        [HttpGet]
        public IActionResult GetImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                Console.WriteLine("[FeatureController.GetImage] Error: FileName is null or empty");
                return NotFound();
            }

            string filePath = Path.Combine(_outputDir, fileName);
            Console.WriteLine($"[FeatureController.GetImage] Attempting to serve file: {filePath}");
            var fileBytes = _fileRepository.ReadFile(filePath);
            if (fileBytes == null)
            {
                Console.WriteLine($"[FeatureController.GetImage] Error: File not found at {filePath}");
                return NotFound();
            }

            string contentType = Path.GetExtension(fileName).ToLower() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };
            Console.WriteLine($"[FeatureController.GetImage] Serving file: {fileName} with content type: {contentType}");
            return File(fileBytes, contentType, fileName);
        }
    }
}
