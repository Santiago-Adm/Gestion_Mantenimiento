using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace MaintenanceSuite.Web.Services;

public class FileUploadService : IFileUploadService
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private const string UploadDirectory = "uploads/reportes";
    private const int MaxFileSizeInMB = 5;

    public FileUploadService(IWebHostEnvironment webHostEnvironment)
    {
        _webHostEnvironment = webHostEnvironment;
    }

    public async Task<List<string>> SaveReportPhotos(IFormFileCollection files)
    {
        var uploadedFiles = new List<string>();
        var uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, UploadDirectory);

        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        foreach (var file in files)
        {
            if (file.Length > 0 && file.Length <= MaxFileSizeInMB * 1024 * 1024)
            {
                if (IsValidImageFile(file))
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadPath, fileName);
                    var relativePath = Path.Combine(UploadDirectory, fileName).Replace("\\", "/");

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    uploadedFiles.Add(relativePath);
                }
            }
        }

        return uploadedFiles;
    }

    public void DeleteReportPhotos(List<string> filePaths)
    {
        foreach (var filePath in filePaths)
        {
            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, filePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }

    private bool IsValidImageFile(IFormFile file)
    {
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(extension);
    }
}