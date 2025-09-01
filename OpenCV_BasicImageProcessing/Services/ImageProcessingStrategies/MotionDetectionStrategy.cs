using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services.ImageProcessingStrategies
{
    public class MotionDetectionStrategy : IProcessingStrategy
    {
        private Mat _prevFrame; // Store previous frame for motion detection
        private bool _hasPrevFrame = false;

        public string Name => "Motion Detection";
        public ProcessingStrategyType Type => ProcessingStrategyType.MotionDetection;

        public Mat Process(Mat input, ProcessingParameters parameters)
        {
            if (input == null || input.Empty())
            {
                Console.WriteLine("[MotionDetection] Error: Input image is null or empty");
                throw new ArgumentException("Input image cannot be null or empty");
            }

            try
            {
                var result = input.Clone();
                if (_hasPrevFrame && !_prevFrame.Empty())
                {
                    using var grayPrev = new Mat();
                    using var grayCurrent = new Mat();
                    Cv2.CvtColor(_prevFrame, grayPrev, ColorConversionCodes.BGR2GRAY);
                    Cv2.CvtColor(input, grayCurrent, ColorConversionCodes.BGR2GRAY);

                    // Apply Gaussian blur to reduce noise
                    Cv2.GaussianBlur(grayPrev, grayPrev, new Size(5, 5), 0);
                    Cv2.GaussianBlur(grayCurrent, grayCurrent, new Size(5, 5), 0);

                    // Compute absolute difference
                    using var diff = new Mat();
                    Cv2.Absdiff(grayPrev, grayCurrent, diff);

                    // Apply threshold
                    using var thresh = new Mat();
                    Cv2.Threshold(diff, thresh, parameters.ThresholdValue, 255, ThresholdTypes.Binary);

                    // Dilate to fill gaps
                    using var dilated = new Mat();
                    Cv2.Dilate(thresh, dilated, null, iterations: 3);

                    // Find contours
                    Point[][] contours;
                    HierarchyIndex[] hierarchy;
                    Cv2.FindContours(dilated, out contours, out hierarchy, RetrievalModes.List, ContourApproximationModes.ApproxSimple);

                    // Draw bounding rectangles
                    bool motionDetected = false;
                    foreach (var contour in contours)
                    {
                        var rect = Cv2.BoundingRect(contour);
                        if (rect.Width * rect.Height > 1000) // Filter small areas
                        {
                            Cv2.Rectangle(result, rect, Scalar.Red, 2);
                            motionDetected = true;
                        }
                    }

                    if (!motionDetected)
                    {
                        Cv2.PutText(result, "No motion detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                    }

                    Console.WriteLine($"[MotionDetection] Processed frame, motion detected: {motionDetected}");
                }
                else
                {
                    Cv2.PutText(result, "Initializing motion detection", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                    Console.WriteLine("[MotionDetection] Initializing with first frame");
                }

                // Update previous frame
                _prevFrame?.Dispose();
                _prevFrame = input.Clone();
                _hasPrevFrame = true;

                return result; // Caller will dispose
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MotionDetection] Error processing frame: {ex.Message}");
                throw;
            }
        }

        public void ProcessVideoFrames(VideoCapture capture, Mat prevFrame, Mat currentFrame, Mat result, ProcessingParameters parameters)
        {
            if (currentFrame == null || currentFrame.Empty() || prevFrame == null || prevFrame.Empty())
            {
                Console.WriteLine("[MotionDetection] Error: Input frames are null or empty");
                return;
            }

            try
            {
                using var grayPrev = new Mat();
                using var grayCurrent = new Mat();
                Cv2.CvtColor(prevFrame, grayPrev, ColorConversionCodes.BGR2GRAY);
                Cv2.CvtColor(currentFrame, grayCurrent, ColorConversionCodes.BGR2GRAY);

                Cv2.GaussianBlur(grayPrev, grayPrev, new Size(5, 5), 0);
                Cv2.GaussianBlur(grayCurrent, grayCurrent, new Size(5, 5), 0);

                using var diff = new Mat();
                Cv2.Absdiff(grayPrev, grayCurrent, diff);

                using var thresh = new Mat();
                Cv2.Threshold(diff, thresh, parameters.ThresholdValue, 255, ThresholdTypes.Binary);

                using var dilated = new Mat();
                Cv2.Dilate(thresh, dilated, null, iterations: 3);

                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(dilated, out contours, out hierarchy, RetrievalModes.List, ContourApproximationModes.ApproxSimple);

                bool motionDetected = false;
                foreach (var contour in contours)
                {
                    var rect = Cv2.BoundingRect(contour);
                    if (rect.Width * rect.Height > 1000)
                    {
                        Cv2.Rectangle(result, rect, Scalar.Red, 2);
                        motionDetected = true;
                    }
                }

                if (!motionDetected)
                {
                    Cv2.PutText(result, "No motion detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                }

                Console.WriteLine($"[MotionDetection] Processed video frame, motion detected: {motionDetected}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[MotionDetection] Error processing video frame: {ex.Message}");
            }
        }
    }
}
