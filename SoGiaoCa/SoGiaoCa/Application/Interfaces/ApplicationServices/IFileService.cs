using Microsoft.AspNetCore.Components.Forms;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface IFileService
{
    /// <summary>
    /// Lưu file vật lý và tạo bản ghi FileDinhKem trong DB
    /// </summary>
    Task<FileDinhKem> UploadFileAsync(IBrowserFile file, string subFolder, int userId);

    /// <summary>
    /// Xóa file vật lý và bản ghi trong DB
    /// </summary>
    Task<bool> DeleteFileAsync(int fileId);
    Task<FileDinhKem> CreateFileEntityAsync(IBrowserFile file, string subFolder, int userId);
}