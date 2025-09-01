namespace OpenCV_BasicImageProcessing.Services
{
    public class ProcessingParameters
    {
        public int CannyThreshold1 { get; set; } = 100;
        public int CannyThreshold2 { get; set; } = 200;
        public int BlurKernelSize { get; set; } = 9;//5
        public int ThresholdValue { get; set; } = 150;//128
        public int MaxFeatures { get; set; } = 500; // For ORB
    }
}
