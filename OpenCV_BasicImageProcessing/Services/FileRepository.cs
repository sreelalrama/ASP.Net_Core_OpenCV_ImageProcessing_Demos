namespace OpenCV_BasicImageProcessing.Services
{
    public class FileRepository : IFileRepository
    {
        private readonly string _outputDir;

        public FileRepository(IWebHostEnvironment env)
        {
            _outputDir = Path.Combine(env.WebRootPath, "output");
            if (!Directory.Exists(_outputDir))
            {
                Directory.CreateDirectory(_outputDir);
            }
        }

        public async Task<string> SaveFileAsync(IFormFile file, string directory)
        {
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(directory, uniqueFileName);
            string dir = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return filePath;
        }

        public bool DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }

        public bool FileExists(string filePath)
        {
            return File.Exists(filePath);
        }

        public byte[] ReadFile(string filePath)
        {
            return File.Exists(filePath) ? File.ReadAllBytes(filePath) : null;
        }
    }
}
