using Microsoft.AspNetCore.Mvc;
using OpenCV_BasicImageProcessing.Models;
using OpenCV_BasicImageProcessing.Services;

namespace OpenCV_BasicImageProcessing.Controllers
{
    public class MotionDetectionController : Controller
    {
        private readonly IFileRepository _fileRepository;
        private readonly IImageProcessor _imageProcessor;
        private readonly string _outputDir;

        public MotionDetectionController(IFileRepository fileRepository, IImageProcessor imageProcessor, IWebHostEnvironment env)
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
            return View(new MotionDetectionProcessingModel());
        }

        [HttpPost]
        public async Task<IActionResult> ProcessFrame(IFormFile frame, int thresholdValue)
        {
            Console.WriteLine($"[MotionDetectionController.ProcessFrame] Action called. Frame size: {frame?.Length}, ThresholdValue: {thresholdValue}");
            if (frame == null || frame.Length == 0)
            {
                Console.WriteLine("[MotionDetectionController.ProcessFrame] Error: No frame uploaded");
                return BadRequest("No frame uploaded.");
            }

            try
            {
                string[] validImageExtensions = { ".jpg", ".jpeg", ".png" };
                string extension = Path.GetExtension(frame.FileName).ToLower();
                if (!validImageExtensions.Contains(extension))
                {
                    Console.WriteLine($"[MotionDetectionController.ProcessFrame] Error: Invalid file extension {extension}");
                    return BadRequest("Invalid frame format. Use JPG or PNG.");
                }

                string baseFileName = $"webcam_frame_{Guid.NewGuid()}{extension}";
                string inputPath = await _fileRepository.SaveFileAsync(frame, _outputDir);
                Console.WriteLine($"[MotionDetectionController.ProcessFrame] Frame saved to {inputPath}");

                // Process frame with MotionDetection strategy
                var results = await _imageProcessor.ProcessImageAsync(
                    inputPath,
                    baseFileName,
                    new ProcessingParameters { ThresholdValue = thresholdValue },
                    ProcessingStrategyType.MotionDetection);

                Console.WriteLine($"[MotionDetectionController.ProcessFrame] Processed images: {string.Join(", ", results.Keys)}");

                // Read the processed frame as base64
                string processedFilePath = Path.Combine(_outputDir, $"motion_detection_{baseFileName}");
                if (_fileRepository.FileExists(processedFilePath))
                {
                    byte[] fileBytes = _fileRepository.ReadFile(processedFilePath);
                    string base64Image = Convert.ToBase64String(fileBytes);
                    _fileRepository.DeleteFile(inputPath);
                    _fileRepository.DeleteFile(processedFilePath);
                    return Json(new { image = $"data:image/jpeg;base64,{base64Image}" });
                }
                else
                {
                    Console.WriteLine($"[MotionDetectionController.ProcessFrame] Error: Processed file not found at {processedFilePath}");
                    _fileRepository.DeleteFile(inputPath);
                    return BadRequest("Failed to process frame.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MotionDetectionController.ProcessFrame] Error: {ex.Message}");
                return BadRequest($"Error processing frame: {ex.Message}");
            }
        }
    }
}
