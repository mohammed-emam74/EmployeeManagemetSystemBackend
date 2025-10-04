using Microsoft.AspNetCore.Http;
using System.IO.Compression;

namespace EmployeeManagemetSystem.Infrastructure.Helper
{
    public static class FileTypeChecker
    {
        private static readonly string[] AllowedImageExtensions =
{
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".heic"
        };
        public static bool ImageFilter(this IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
                return false;
            return true;
        }
    }

}
