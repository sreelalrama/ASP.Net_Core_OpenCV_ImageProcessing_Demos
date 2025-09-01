using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services
{
    public class ImageProcessor : IImageProcessor
    {
        private readonly IFileRepository _fileRepository;
        private readonly IEnumerable<IProcessingStrategy> _strategies;
        private readonly string _outputDir;

        public ImageProcessor(IFileRepository fileRepository, IEnumerable<IProcessingStrategy> strategies, IWebHostEnvironment env)
        {
            _fileRepository = fileRepository;
            _strategies = strategies;
            _outputDir = Path.Combine(env.WebRootPath, "output");
        }

        public async Task<Dictionary<string, string>> ProcessImageAsync(string inputPath, string baseFileName, ProcessingParameters parameters, ProcessingStrategyType strategyTypes)
        {
            var results = new Dictionary<string, string>();
            using var src = Cv2.ImRead(inputPath, ImreadModes.Color);
            if (src.Empty())
            {
                throw new Exception("Could not load the image.");
            }

            var selectedStrategies = _strategies
               .Where(s => (strategyTypes & s.Type) == s.Type)
               .ToList();

            if (!selectedStrategies.Any())
            {
                Console.WriteLine("[ImageProcessor] Warning: No valid strategies selected");
                return results;
            }

            foreach (var strategy in selectedStrategies)
            {
                using var processed = strategy.Process(src, parameters);
                string outputPath = Path.Combine(_outputDir, $"{strategy.Name.Replace(" ", "_").ToLower()}_{baseFileName}");
                Cv2.ImWrite(outputPath, processed);
                results.Add(strategy.Name, $"/output/{Path.GetFileName(outputPath)}");
            }

            return results;
        }
    }
}
