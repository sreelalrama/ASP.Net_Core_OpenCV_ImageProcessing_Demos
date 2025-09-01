using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services.ImageProcessingStrategies
{
    public class FeatureDetectionStrategy : IProcessingStrategy
    {
        public string Name => "Feature Detection";
        public ProcessingStrategyType Type => ProcessingStrategyType.FeatureDetection;
        public Mat Process(Mat input, ProcessingParameters parameters)
        {
            // Validate input
            if (input == null || input.Empty())
            {
                Console.WriteLine("[FeatureDetection] Error: Input image is null or empty");
                throw new ArgumentException("Input image cannot be null or empty");
            }

            try
            {
                // Preprocessing: Convert to grayscale
                using var gray = new Mat();
                Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);

                // Initialize ORB detector
                using var orb = ORB.Create(nFeatures: parameters.MaxFeatures, scaleFactor: 1.2f, nLevels: 8);
                KeyPoint[] keypoints;
                using var descriptors = new Mat();
                orb.DetectAndCompute(gray, null, out keypoints, descriptors);

                Console.WriteLine($"[FeatureDetection] Detected {keypoints.Length} keypoints");

                // Clone input for output
                var result = input.Clone();

                // Draw keypoints
                Cv2.DrawKeypoints(input, keypoints, result, Scalar.Green, DrawMatchesFlags.DrawRichKeypoints);

                // If no keypoints detected, add text
                if (keypoints.Length == 0)
                {
                    Console.WriteLine("[FeatureDetection] No keypoints detected, adding text to image");
                    Cv2.PutText(result, "No keypoints detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                }

                Console.WriteLine("[FeatureDetection] Returning processed image");
                return result; // Caller will dispose
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FeatureDetection] Error processing image: {ex.Message}");
                throw;
            }
        }

        public void ProcessVideoFrames(VideoCapture capture, Mat prevFrame, Mat currentFrame, Mat result, ProcessingParameters parameters)
        {
            if (currentFrame == null || currentFrame.Empty())
            {
                Console.WriteLine("[FeatureDetection] Error: Current frame is null or empty");
                return;
            }

            try
            {
                using var gray = new Mat();
                Cv2.CvtColor(currentFrame, gray, ColorConversionCodes.BGR2GRAY);

                using var orb = ORB.Create(nFeatures: parameters.MaxFeatures, scaleFactor: 1.2f, nLevels: 8);
                KeyPoint[] keypoints;
                using var descriptors = new Mat();
                orb.DetectAndCompute(gray, null, out keypoints, descriptors);

                Console.WriteLine($"[FeatureDetection] Detected {keypoints.Length} keypoints in video frame");

                currentFrame.CopyTo(result); // Copy current frame to result
                Cv2.DrawKeypoints(currentFrame, keypoints, result, Scalar.Green, DrawMatchesFlags.DrawRichKeypoints);

                if (keypoints.Length == 0)
                {
                    Console.WriteLine("[FeatureDetection] No keypoints detected in video frame, adding text");
                    Cv2.PutText(result, "No keypoints detected", new Point(10, 30), HersheyFonts.HersheySimplex, 1.0, Scalar.Yellow, 2);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FeatureDetection] Error processing video frame: {ex.Message}");
            }
        }
    }
}
