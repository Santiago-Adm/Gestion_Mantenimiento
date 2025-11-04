using Microsoft.AspNetCore.Http;

namespace MaintenanceSuite.Web.Services;

public interface IFileUploadService
{
    Task<List<string>> SaveReportPhotos(IFormFileCollection files);
    void DeleteReportPhotos(List<string> filePaths);
}