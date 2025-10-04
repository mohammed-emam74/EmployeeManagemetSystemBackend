using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;


namespace EmployeeManagemetSystem.Infrastructure.Helper
{
    public class UploadFileManager : IUploadFileManager
    {
        private readonly string _baseUploadPath;
        private readonly IWebHostEnvironment _env;

        public UploadFileManager(IConfiguration configuration, IWebHostEnvironment env)
        {
            _env = env;

            var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            _baseUploadPath = configuration["ServerUploadPath"]
                              ?? Path.Combine(webRoot, "upload");

            if (!Directory.Exists(_baseUploadPath))
            {
                Directory.CreateDirectory(_baseUploadPath);
            }
        }
        public async Task<List<string>> UploadFile(List<IFormFile> files, string entityType, string entityId, string propertyName)
        {
            var uploadedFileNames = new List<string>();
            // Build the folder path
            string folderPath = Path.Combine(_baseUploadPath, entityType, entityId.ToString(), propertyName);

            // Ensure directory exists
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            foreach (var file in files)
            {
                if (file == null || file.Length == 0) continue;

                var originalFileName = Path.GetFileName(file.FileName);
                var fileName = EnsureUniqueFileName(folderPath, originalFileName);
                var fullPath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(fullPath, FileMode.Create);
                await file.CopyToAsync(stream);

                uploadedFileNames.Add(fileName);
            }

            return uploadedFileNames;
        }
        public async Task<bool> DeleteFile(string containerName, long entityId, string subfolder, string fileName)
        {
            try
            {
                //var folderPath = Path.Combine("wwwroot", containerName, entityId.ToString(), subfolder);
                //var filePath = Path.Combine(folderPath, fileName);
                var folderPath = Path.Combine(_baseUploadPath, containerName, entityId.ToString(), subfolder);
                var filePath = Path.Combine(folderPath, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return await System.Threading.Tasks.Task.FromResult(true); // Simulating async
                }

                return await System.Threading.Tasks.Task.FromResult(false);
            }
            catch (Exception ex)
            {
                // Log the exception here
                return await System.Threading.Tasks.Task.FromResult(false);
            }
        }


        private string EnsureUniqueFileName(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
            var ext = Path.GetExtension(fileName);
            int counter = 1;

            while (System.IO.File.Exists(filePath))
            {
                var tempFileName = $"{fileNameWithoutExt}({counter}){ext}";
                filePath = Path.Combine(folderPath, tempFileName);
                counter++;
            }

            return Path.GetFileName(filePath);
        }

        public async Task<string> UploadFile(IFormFile file, string moduleName, long parentId, string subFolder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            // Build the folder path: baseUploadPath/moduleName/parentId/subFolder
            string folderPath = Path.Combine(_baseUploadPath, moduleName, parentId.ToString(), subFolder);

            if (!File.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var extension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return file name
            return fileName;
        }

    }

}
