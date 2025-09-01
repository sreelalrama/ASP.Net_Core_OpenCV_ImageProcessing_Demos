namespace OpenCV_BasicImageProcessing.Models
{
    //public class ImageProcessingModel
    //{
    //    public Dictionary<string, string> ProcessedImages { get; set; } = new Dictionary<string, string>();
    //}

    public class ImageProcessingModel
    {
        public Dictionary<string, string> ProcessedImages { get; set; } = new Dictionary<string, string>();
        public int CannyThreshold1 { get; set; } = 100;
        public int CannyThreshold2 { get; set; } = 200;
        public int BlurKernelSize { get; set; } = 5;
        public int ThresholdValue { get; set; } = 128;
        public bool IsVideo { get; set; } = false;
    }
}
