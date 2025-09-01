namespace OpenCV_BasicImageProcessing.Services
{
    public interface IFileRepository
    {
        Task<string> SaveFileAsync(IFormFile file, string directory);
        bool DeleteFile(string filePath);
        bool FileExists(string filePath);
        byte[] ReadFile(string filePath);
    
    }
}
