namespace OpenCV_BasicImageProcessing.Models
{
    public class FeatureProcessingModel
    {
        public Dictionary<string, string> ProcessedImages { get; set; } = new Dictionary<string, string>();
        public int MaxFeatures { get; set; } = 500; // Default number of ORB keypoints
    }
}
