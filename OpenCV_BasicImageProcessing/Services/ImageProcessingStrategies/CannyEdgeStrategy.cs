using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services
{
    public class CannyEdgeStrategy : IProcessingStrategy
    {
        public string Name => "Canny Edge";
        public ProcessingStrategyType Type => ProcessingStrategyType.CannyEdge;

        public Mat Process(Mat input, ProcessingParameters parameters)
        {
            using var gray = new Mat();
            Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);
            var canny = new Mat();
            Cv2.Canny(gray, canny, parameters.CannyThreshold1, parameters.CannyThreshold2);
            return canny;
        }

        public void ProcessVideoFrames(VideoCapture capture, Mat prevFrame, Mat currentFrame, Mat result, ProcessingParameters parameters)
        {
            if (currentFrame == null || currentFrame.Empty())
            {
                Console.WriteLine("[CannyEdge] Error: Current frame is null or empty");
                return;
            }

            try
            {
                using var gray = new Mat();
                Cv2.CvtColor(currentFrame, gray, ColorConversionCodes.BGR2GRAY);
                using var blurred = new Mat();
                Cv2.GaussianBlur(gray, blurred, new Size(5, 5), 0);
                using var edges = new Mat();
                Cv2.Canny(blurred, edges, parameters.CannyThreshold1, parameters.CannyThreshold2);
                Cv2.CvtColor(edges, result, ColorConversionCodes.GRAY2BGR); // Convert to BGR for consistency
                Console.WriteLine($"[CannyEdge] Processed video frame with thresholds {parameters.CannyThreshold1}, {parameters.CannyThreshold2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CannyEdge] Error processing video frame: {ex.Message}");
            }
        }
    }
}
