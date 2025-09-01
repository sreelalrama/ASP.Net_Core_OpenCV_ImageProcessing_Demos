using OpenCvSharp;

namespace OpenCV_BasicImageProcessing.Services
{
    public interface IProcessingStrategy
    {
        string Name { get; }
        ProcessingStrategyType Type { get; }
        Mat Process(Mat input, ProcessingParameters parameters);
        void ProcessVideoFrames(VideoCapture capture, Mat prevFrame, Mat currentFrame, Mat result, ProcessingParameters parameters);
    }
}
