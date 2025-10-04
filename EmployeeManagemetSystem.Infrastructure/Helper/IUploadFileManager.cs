using Microsoft.AspNetCore.Http;

namespace EmployeeManagemetSystem.Infrastructure.Helper
{
    public interface IUploadFileManager
    {
        Task<List<string>> UploadFile(List<IFormFile> files, string entityType, string entityId, string propertyName);
        Task<bool> DeleteFile(string containerName, long entityId, string subfolder, string fileName);
        Task<string> UploadFile(IFormFile file, string moduleName, long parentId, string subFolder);
    }
}
