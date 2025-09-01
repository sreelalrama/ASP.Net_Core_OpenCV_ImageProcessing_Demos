using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services
{
    public class HumanDetectionStrategy : IProcessingStrategy
    {
        private HOGDescriptor _hog;
        public string Name => "Human Detection";
        public ProcessingStrategyType Type => ProcessingStrategyType.HumanDetection;

        public HumanDetectionStrategy()
        {
            _hog = new HOGDescriptor();
            _hog.SetSVMDetector(HOGDescriptor.GetDefaultPeopleDetector());
        }

        public Mat Process(Mat input, ProcessingParameters parameters)
        {
            //using var gray = new Mat();
            //Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);
            //var hog = new HOGDescriptor();
            //hog.SetSVMDetector(HOGDescriptor.GetDefaultPeopleDetector());
            //var rects = hog.DetectMultiScale(gray);
            //var result = input.Clone();
            //foreach (var rect in rects)
            //{
            //    Cv2.Rectangle(result, rect, Scalar.Red, 2);
            //}
            //return result;

            // Validate input
            //if (input == null || input.Empty())
            //{
            //    Console.WriteLine("[HumanDetection] Error: Input image is null or empty");
            //    throw new ArgumentException("Input image cannot be null or empty");
            //}

            //try
            //{
            //    // Preprocessing
            //    using var gray = new Mat();
            //    Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);

            //    // Apply Gaussian blur to reduce noise
            //    Cv2.GaussianBlur(gray, gray, new Size(5, 5), 0);

            //    // Resize image to improve detection (HOG expects humans ~64x128 pixels)
            //    double scaleFactor = 1.0;
            //    if (input.Height > 720)
            //    {
            //        scaleFactor = 720.0 / input.Height;
            //        Cv2.Resize(gray, gray, new Size(0,0), scaleFactor, scaleFactor, InterpolationFlags.Linear);
            //        Console.WriteLine($"[HumanDetection] Resized image to height 720 (scale: {scaleFactor})");
            //    }

            //    // Initialize HOG descriptor
            //    using var hog = new HOGDescriptor();
            //    hog.SetSVMDetector(HOGDescriptor.GetDefaultPeopleDetector());

            //    // Detect humans with compatible parameters
            //    var rects = hog.DetectMultiScale(
            //        gray,
            //        winStride: new Size(8, 8),
            //        padding: new Size(32, 32),
            //        scale: 1.05
            //    );

            //    Console.WriteLine($"[HumanDetection] Detected {rects.Length} humans");

            //    // Clone input for output (do not dispose result yet)
            //    var result = input.Clone();

            //    // Draw rectangles around detected humans
            //    foreach (var rect in rects)
            //    {
            //        // Adjust rectangle coordinates if image was resized
            //        var adjustedRect = new Rect(
            //            (int)(rect.X / scaleFactor),
            //            (int)(rect.Y / scaleFactor),
            //            (int)(rect.Width / scaleFactor),
            //            (int)(rect.Height / scaleFactor)
            //        );
            //        Cv2.Rectangle(result, adjustedRect, Scalar.Red, 2);
            //        Console.WriteLine($"[HumanDetection] Drawing rectangle at {adjustedRect}");
            //    }

            //    // If no humans detected, add text
            //    if (rects.Length == 0)
            //    {
            //        Console.WriteLine("[HumanDetection] No humans detected, adding text to image");
            //        Cv2.PutText(result, "No humans detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
            //    }

            //    Console.WriteLine("[HumanDetection] Returning processed image");
            //    return result; // Caller will dispose
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"[HumanDetection] Error processing image: {ex.Message}");
            //    throw;
            //}

            //gemini
            // Clone the input image to avoid modifying the original.
            //Mat output = input.Clone();

            //// Check if the input is a color image; if so, convert it to grayscale.
            //Mat gray = input.Channels() > 1 ? input.CvtColor(ColorConversionCodes.BGR2GRAY) : input.Clone();

            //// Apply a Gaussian blur to reduce noise and help with edge detection.
            //// The blur kernel size must be an odd number.
            //int blurSize = parameters.BlurKernelSize % 2 == 0 ? parameters.BlurKernelSize + 1 : parameters.BlurKernelSize;
            //Mat blurred = gray.GaussianBlur(new Size(blurSize, blurSize), 0);

            //// Apply a simple binary threshold to the blurred image.
            //Mat thresh = blurred.Threshold(parameters.ThresholdValue, 255, ThresholdTypes.Binary);

            //// Perform Canny edge detection to find edges in the image.
            //Mat edges = thresh.Canny(parameters.CannyThreshold1, parameters.CannyThreshold2);

            //// Find contours from the edges.
            //Point[][] contours;
            //HierarchyIndex[] hierarchy;
            //edges.FindContours(out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            //// Iterate through all the found contours.
            //foreach (var contour in contours)
            //{
            //    // Filter contours based on a heuristic (size, aspect ratio) to find human-like shapes.
            //    // The heuristic below is a simple example and may need adjustment.
            //    double area = Cv2.ContourArea(contour);
            //    if (area > 500) // Filter out small noise
            //    {
            //        // Get the bounding box for the contour.
            //        Rect boundingBox = Cv2.BoundingRect(contour);
            //        double aspectRatio = (double)boundingBox.Width / boundingBox.Height;

            //        // A simple heuristic for a person: tall and thin.
            //        // You can adjust these values for better results.
            //        if (aspectRatio > 0.3 && aspectRatio < 1.0)
            //        {
            //            // Draw a rectangle around the detected shape.
            //            Cv2.Rectangle(output, boundingBox, Scalar.Red, 2);
            //        }
            //    }
            //}
            //return output;

            //HOG
            // Clone the input image to avoid modifying the original.
            Mat output = input.Clone();

            HDProcessingParameters parameters1 = new HDProcessingParameters();

            // Use the HOG descriptor to detect humans in the image.
            // It returns an array of Rects for each detected human.
            Rect[] foundLocations = _hog.DetectMultiScale(
                input,
                hitThreshold: parameters1.HitThreshold,
                winStride: parameters1.WinStride,
                scale: parameters1.ScaleFactor
            );

            // Iterate through all the detected locations.
            foreach (var rect in foundLocations)
            {
                // Draw a rectangle around the detected human.
                // You can adjust the color and thickness here.
                Cv2.Rectangle(output, rect, Scalar.Red, 2);
            }

            return output;
        }

        public void ProcessVideoFrames(VideoCapture capture, Mat prevFrame, Mat currentFrame, Mat result, ProcessingParameters parameters)
        {
            if (currentFrame == null || currentFrame.Empty())
            {
                Console.WriteLine("[HumanDetection] Error: Current frame is null or empty");
                return;
            }

            try
            {
                currentFrame.CopyTo(result); // Copy current frame to result
                Rect[] foundLocations = _hog.DetectMultiScale(
                    currentFrame,
                    // finalThreshold: 0.0, // Commented as per previous fix
                    // useMeanshiftGrouping: false // Commented as per previous fix
                    winStride: new Size(8, 8),
                    padding: new Size(32, 32),
                    scale: 1.05);

                Console.WriteLine($"[HumanDetection] Detected {foundLocations.Length} humans in video frame");

                foreach (var rect in foundLocations)
                {
                    Cv2.Rectangle(result, rect, Scalar.Red, 2);
                }

                if (foundLocations.Length == 0)
                {
                    Console.WriteLine("[HumanDetection] No humans detected in video frame, adding text");
                    Cv2.PutText(result, "No humans detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HumanDetection] Error processing video frame: {ex.Message}");
            }
        }

    }

    public class HDProcessingParameters
    {
        // The scale factor to use when scaling the image.
        // Smaller values can improve detection accuracy but increase processing time.
        public double ScaleFactor { get; set; } = 1.05;

        // The threshold for filtering weak detections.
        // Smaller values can lead to more detections but also more false positives.
        public double HitThreshold { get; set; } = 0;

        // The window stride, which specifies the step size for the detection window.
        public Size WinStride { get; set; } = new Size(8, 8);
    }
}

