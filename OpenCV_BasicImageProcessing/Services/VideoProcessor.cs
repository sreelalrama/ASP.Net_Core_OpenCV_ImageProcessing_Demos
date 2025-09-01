using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services
{
    public class VideoProcessor : IVideoProcessor
    {
        private readonly IEnumerable<IProcessingStrategy> _strategies;
        private readonly IFileRepository _fileRepository;
        private readonly string _outputDir;

        public VideoProcessor(IEnumerable<IProcessingStrategy> strategies, IFileRepository fileRepository, IWebHostEnvironment env)
        {
            _strategies = strategies;
            _fileRepository = fileRepository;
            _outputDir = Path.Combine(env.WebRootPath, "output");
            if (!Directory.Exists(_outputDir))
            {
                Directory.CreateDirectory(_outputDir);
            }
        }

        public async Task<Dictionary<string, string>> ProcessVideoAsync(string inputPath, string baseFileName, ProcessingParameters parameters, ProcessingStrategyType strategyTypes = ProcessingStrategyType.None)
        {
            var results = new Dictionary<string, string>();
            using var capture = new VideoCapture(inputPath);
            if (!capture.IsOpened())
            {
                Console.WriteLine($"[VideoProcessor] Error: Could not open video at {inputPath}");
                throw new Exception("Could not open the video.");
            }

            using var prevFrame = new Mat();
            using var currentFrame = new Mat();
            using var resultFrame = new Mat();
            int frameCount = 0;
            int maxFrames = 5;
            bool hasPrevFrame = false;

            var selectedStrategies = _strategies
                .Where(s => (strategyTypes & s.Type) == s.Type)
                .ToList();

            if (!selectedStrategies.Any())
            {
                Console.WriteLine("[VideoProcessor] Warning: No valid strategies selected");
                return results;
            }

            while (capture.Read(currentFrame) && frameCount < maxFrames)
            {
                if (currentFrame.Empty())
                {
                    Console.WriteLine($"[VideoProcessor] Empty frame at index {frameCount}");
                    break;
                }

                currentFrame.CopyTo(resultFrame); // Initialize result frame
                if (hasPrevFrame)
                {
                    foreach (var strategy in selectedStrategies)
                    {
                        try
                        {
                            // Create a new result frame for each strategy to avoid overwriting
                            using var strategyResult = currentFrame.Clone();
                            strategy.ProcessVideoFrames(capture, prevFrame, currentFrame, strategyResult, parameters);

                            // Save only frames with significant output (e.g., motion detected)
                            string outputFileName = $"{strategy.Name.Replace(" ", "_").ToLower()}_frame_{frameCount}_{baseFileName}";
                            string outputPath = Path.Combine(_outputDir, outputFileName);
                            Cv2.ImWrite(outputPath, strategyResult);
                            Console.WriteLine($"[VideoProcessor] Saved processed frame: {outputPath}");
                            if (_fileRepository.FileExists(outputPath))
                            {
                                results.Add($"{strategy.Name} Frame {frameCount}", $"/MotionDetection/GetImage?fileName={Path.GetFileName(outputPath)}");
                            }
                            else
                            {
                                Console.WriteLine($"[VideoProcessor] Error: Failed to save {outputPath}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[VideoProcessor] Error processing with {strategy.Name}: {ex.Message}");
                        }
                    }
                }

                // Update previous frame
                currentFrame.CopyTo(prevFrame);
                hasPrevFrame = true;
                frameCount++;
            }

            return results;
        }
      
    }
}
