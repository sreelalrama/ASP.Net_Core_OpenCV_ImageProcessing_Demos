namespace OpenCV_BasicImageProcessing.Services
{
    public interface IImageProcessor
    {
        Task<Dictionary<string, string>> ProcessImageAsync(string inputPath,
            string baseFileName, 
            ProcessingParameters parameters, ProcessingStrategyType strategyTypes);
    }
}
