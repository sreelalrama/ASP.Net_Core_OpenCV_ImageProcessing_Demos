namespace OpenCV_BasicImageProcessing.Services
{
    public interface IVideoProcessor
    {
        Task<Dictionary<string, string>> ProcessVideoAsync(string inputPath, 
            string baseFileName, 
            ProcessingParameters parameters, ProcessingStrategyType strategyTypes);
    }
}
