using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OpenCV_BasicImageProcessing.Models;
using OpenCvSharp;
using System.IO;
using System.Threading.Tasks;

namespace OpenCV_BasicImageProcessing.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}


        private readonly string _outputDir;

        public HomeController(IWebHostEnvironment env)
        {
            _outputDir = Path.Combine(env.WebRootPath, "output");
        }

        public IActionResult Index()
        {
            return View(new ImageProcessingModel());
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                ViewBag.Error = "Please upload a valid image.";
                return View("Index", new ImageProcessingModel());
            }

            var model = new ImageProcessingModel();
            try
            {
                // Save uploaded image temporarily
                string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                string inputPath = Path.Combine(_outputDir, uniqueFileName);
                using (var stream = new FileStream(inputPath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Load image with OpenCvSharp
                using var src = Cv2.ImRead(inputPath, ImreadModes.Color);
                if (src.Empty())
                {
                    ViewBag.Error = "Error: Could not load the image.";
                    return View("Index", model);
                }

                // Process images and store results
                model.ProcessedImages = ProcessImage(src, uniqueFileName);

                // Clean up uploaded image
                System.IO.File.Delete(inputPath);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error processing image: {ex.Message}";
            }

            return View("Index", model);
        }

        private Dictionary<string, string> ProcessImage(Mat src, string baseFileName)
        {
            var results = new Dictionary<string, string>();

            // 1. Basic Operations
            // Resizing (scale to 50% of original size)
            using var resized = new Mat();
            Cv2.Resize(src, resized, new Size(0, 0), 0.5, 0.5, InterpolationFlags.Linear);
            string resizedPath = Path.Combine(_outputDir, $"resized_{baseFileName}");
            Cv2.ImWrite(resizedPath, resized);
            results.Add("Resized", $"/output/resized_{baseFileName}");

            // Cropping (crop a 200x200 region from the center)
            int cropSize = Math.Min(200, Math.Min(src.Width, src.Height));
            var cropRect = new Rect(src.Width / 2 - cropSize / 2, src.Height / 2 - cropSize / 2, cropSize, cropSize);
            using var cropped = new Mat(src, cropRect);
            string croppedPath = Path.Combine(_outputDir, $"cropped_{baseFileName}");
            Cv2.ImWrite(croppedPath, cropped);
            results.Add("Cropped", $"/output/cropped_{baseFileName}");

            // Rotating (rotate 45 degrees)
            using var rotated = new Mat();
            var center = new Point2f(src.Width / 2f, src.Height / 2f);
            using var rotationMatrix = Cv2.GetRotationMatrix2D(center, 45, 1.0);
            Cv2.WarpAffine(src, rotated, rotationMatrix, src.Size());
            string rotatedPath = Path.Combine(_outputDir, $"rotated_{baseFileName}");
            Cv2.ImWrite(rotatedPath, rotated);
            results.Add("Rotated", $"/output/rotated_{baseFileName}");

            // Flipping (horizontal flip)
            using var flipped = new Mat();
            Cv2.Flip(src, flipped, FlipMode.X);
            string flippedPath = Path.Combine(_outputDir, $"flipped_{baseFileName}");
            Cv2.ImWrite(flippedPath, flipped);
            results.Add("Flipped", $"/output/flipped_{baseFileName}");

            // 2. Color Space Conversions
            // Convert to Grayscale
            using var gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
            string grayPath = Path.Combine(_outputDir, $"grayscale_{baseFileName}");
            Cv2.ImWrite(grayPath, gray);
            results.Add("Grayscale", $"/output/grayscale_{baseFileName}");

            // Convert to HSV
            using var hsv = new Mat();
            Cv2.CvtColor(src, hsv, ColorConversionCodes.BGR2HSV);
            string hsvPath = Path.Combine(_outputDir, $"hsv_{baseFileName}");
            Cv2.ImWrite(hsvPath, hsv);
            results.Add("HSV", $"/output/hsv_{baseFileName}");

            // 3. Filtering
            // Gaussian Blur (5x5 kernel)
            using var blurred = new Mat();
            Cv2.GaussianBlur(src, blurred, new Size(5, 5), 0);
            string blurredPath = Path.Combine(_outputDir, $"blurred_{baseFileName}");
            Cv2.ImWrite(blurredPath, blurred);
            results.Add("Blurred", $"/output/blurred_{baseFileName}");

            // Sharpening (using a custom kernel)
            using var sharpened = new Mat();
            float[] kernelData = { 0, -1, 0, -1, 5, -1, 0, -1, 0 };
            //using var kernel = new Mat (3, 3, MatType.CV_32F,  new Scalar();
            //var newMat = Mat.FromArray(kernelData,3,3, MatType.CV_32F); 
            //float[] kernelData = { 0, -1, 0, -1, 5, -1, 0, -1, 0 };
            //using var kernel = Mat.FromArray(kernelData, 3, 3, MatType.CV_32F);

            using var kernel = new Mat(3, 3, MatType.CV_32F); // Create empty 3x3 float matrix
                                                              // Manually set kernel values
            kernel.Set(0, 0, 0f); kernel.Set(0, 1, -1f); kernel.Set(0, 2, 0f);
            kernel.Set(1, 0, -1f); kernel.Set(1, 1, 5f); kernel.Set(1, 2, -1f);
            kernel.Set(2, 0, 0f); kernel.Set(2, 1, -1f); kernel.Set(2, 2, 0f);

            Cv2.Filter2D(src, sharpened, -1, kernel);
            string sharpenedPath = Path.Combine(_outputDir, $"sharpened_{baseFileName}");
            Cv2.ImWrite(sharpenedPath, sharpened);
            results.Add("Sharpened", $"/output/sharpened_{baseFileName}");

            // Canny Edge Detection
            using var canny = new Mat();
            Cv2.Canny(gray, canny, 100, 200);
            string cannyPath = Path.Combine(_outputDir, $"canny_{baseFileName}");
            Cv2.ImWrite(cannyPath, canny);
            results.Add("Canny Edge", $"/output/canny_{baseFileName}");

            // 4. Morphological Operations
            using var kernelMorph = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(5, 5));

            // Erosion
            using var eroded = new Mat();
            Cv2.Erode(src, eroded, kernelMorph);
            string erodedPath = Path.Combine(_outputDir, $"eroded_{baseFileName}");
            Cv2.ImWrite(erodedPath, eroded);
            results.Add("Eroded", $"/output/eroded_{baseFileName}");

            // Dilation
            using var dilated = new Mat();
            Cv2.Dilate(src, dilated, kernelMorph);
            string dilatedPath = Path.Combine(_outputDir, $"dilated_{baseFileName}");
            Cv2.ImWrite(dilatedPath, dilated);
            results.Add("Dilated", $"/output/dilated_{baseFileName}");

            // 5. Histogram Equalization (on grayscale)
            using var histEqualized = new Mat();
            Cv2.EqualizeHist(gray, histEqualized);
            string histEqPath = Path.Combine(_outputDir, $"hist_equalized_{baseFileName}");
            Cv2.ImWrite(histEqPath, histEqualized);
            results.Add("Histogram Equalized", $"/output/hist_equalized_{baseFileName}");

            // 6. Thresholding (binary thresholding on grayscale)
            using var thresholded = new Mat();
            Cv2.Threshold(gray, thresholded, 128, 255, ThresholdTypes.Binary);
            string thresholdedPath = Path.Combine(_outputDir, $"thresholded_{baseFileName}");
            Cv2.ImWrite(thresholdedPath, thresholded);
            results.Add("Thresholded", $"/output/thresholded_{baseFileName}");

            return results;
        }
    }
}
