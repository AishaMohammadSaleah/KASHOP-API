using KASHOP.DAL;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public class FileService : IFileService
    {
        private static readonly string[] _allowedExtensions = { ".png", ".jpg", ".webp", ".jpeg", ".svg" };
        private const long _maxFileSize = 5 * 1024 * 1024;

        public async Task<Result<string>> UploadAsync(IFormFile file)
        {
            try
            {
                if (file is null || file.Length <= 0)
                {
                    return new Result<string>
                    {
                        Success = false,
                        Message = "No file was provided"
                    };
                }

                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!_allowedExtensions.Contains(extension))
                {
                    return new Result<string>
                    {
                        Success = false,
                        Message = $"File type {extension} is not allowed"
                    };
                }

                if (file.Length > _maxFileSize)
                {
                    return new Result<string>
                    {
                        Success = false,
                        Message = "File size exceeds the allowed limit (5 MB)"
                    };
                }

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "images");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = File.Create(filePath))
                {
                    await file.CopyToAsync(stream);
                }

                return new Result<string>
                {
                    Success = true,
                    Message = "File uploaded successfully",
                    Data = fileName
                };
            }
            catch (Exception ex)
            {
                return new Result<string>
                {
                    Success = false,
                    Message = ex.InnerException?.Message ?? ex.Message
                };
            }
        }
    }
}