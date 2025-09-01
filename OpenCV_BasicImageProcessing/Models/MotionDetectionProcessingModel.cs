namespace OpenCV_BasicImageProcessing.Models
{
    public class MotionDetectionProcessingModel
    {
        public List<string> ProcessedImagesBase64 { get; set; } = new List<string>(); // Base64-encoded images
        public int ThresholdValue { get; set; } = 25; // Default threshold for motion detection
    }
}
