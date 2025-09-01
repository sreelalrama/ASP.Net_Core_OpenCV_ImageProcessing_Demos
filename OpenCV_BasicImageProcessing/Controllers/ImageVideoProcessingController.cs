using Microsoft.AspNetCore.Mvc;
using OpenCV_BasicImageProcessing.Models;
using OpenCV_BasicImageProcessing.Services;
using System.Diagnostics;
using OpenCvSharp;
using System.IO;
using System.Threading.Tasks;

namespace OpenCV_BasicImageProcessing.Controllers
{
    public class ImageVideoProcessingController : Controller
    {
        private readonly IFileRepository _fileRepository;
        private readonly IImageProcessor _imageProcessor;
        private readonly IVideoProcessor _videoProcessor;

        public ImageVideoProcessingController(IFileRepository fileRepository, IImageProcessor imageProcessor, IVideoProcessor videoProcessor)
        {
            _fileRepository = fileRepository;
            _imageProcessor = imageProcessor;
            _videoProcessor = videoProcessor;
        }

        public IActionResult Index()
        {
            return View(new ImageProcessingModel());
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile image, ImageProcessingModel model)
        {
            if (image == null || image.Length == 0)
            {
                ViewBag.Error = "Please upload a valid image or video.";
                return View("Index", new ImageProcessingModel());
            }

            try
            {
                string[] validImageExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };
                string[] validVideoExtensions = { ".mp4", ".avi", ".mov" };
                string extension = Path.GetExtension(image.FileName).ToLower();
                if (!validImageExtensions.Contains(extension) && !validVideoExtensions.Contains(extension))
                {
                    ViewBag.Error = "Please upload a valid image (JPG, PNG, BMP) or video (MP4, AVI, MOV).";
                    return View("Index", model);
                }

                string inputPath = await _fileRepository.SaveFileAsync(image, Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output"));
                model.IsVideo = validVideoExtensions.Contains(extension);
                model.ProcessedImages = model.IsVideo
                    ? await _videoProcessor.ProcessVideoAsync(inputPath, Path.GetFileName(inputPath), new ProcessingParameters
                    {
                        CannyThreshold1 = model.CannyThreshold1,
                        CannyThreshold2 = model.CannyThreshold2,
                        BlurKernelSize = model.BlurKernelSize,
                        ThresholdValue = model.ThresholdValue
                    }, ProcessingStrategyType.None)
                    : await _imageProcessor.ProcessImageAsync(inputPath, Path.GetFileName(inputPath), new ProcessingParameters
                    {
                        CannyThreshold1 = model.CannyThreshold1,
                        CannyThreshold2 = model.CannyThreshold2,
                        BlurKernelSize = model.BlurKernelSize,
                        ThresholdValue = model.ThresholdValue
                    }, ProcessingStrategyType.HumanDetection);

                _fileRepository.DeleteFile(inputPath);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error processing file: {ex.Message}";
            }

            return View("Index", model);
        }

        [HttpGet]
        public IActionResult GetImage(string fileName)
        {
            var fileBytes = _fileRepository.ReadFile(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "output", fileName));
            if (fileBytes == null)
            {
                return NotFound();
            }
            string contentType = Path.GetExtension(fileName).ToLower() == ".png" ? "image/png" : "image/jpeg";
            return File(fileBytes, contentType, fileName);
        }
    }
}
