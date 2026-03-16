using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Application;

public class FileService : IFileService
{
    private readonly IDbContextFactory<SGCDbContext> _dbFactory;
    private readonly IWebHostEnvironment _env;

    public FileService(IDbContextFactory<SGCDbContext> dbFactory, IWebHostEnvironment env)
    {
        _dbFactory = dbFactory;
        _env = env;
    }



    public async Task<FileDinhKem> CreateFileEntityAsync(IBrowserFile file, string subFolder, int userId)
    {
        var now = DateTime.Now;
        var fileExtension = Path.GetExtension(file.Name);
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";

        // Xác định đường dẫn wwwroot/uploads/subFolder
        var relativePath = Path.Combine("uploads", subFolder);
        var physicalPath = Path.Combine(_env.WebRootPath, relativePath);

        if (!Directory.Exists(physicalPath)) Directory.CreateDirectory(physicalPath);

        var filePath = Path.Combine(physicalPath, uniqueFileName);

        // 1. Lưu file vật lý vào server
        using (var stream = file.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024)) // Tăng lên 50MB
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await stream.CopyToAsync(fileStream);
            }
        }

        // 2. Trả về thực thể Entity để hàm chính thực hiện lưu DB chung Transaction
        return new FileDinhKem
        {
            TenFileGoc = file.Name,
            TenFile = uniqueFileName,
            DuongDanFile = $"/{relativePath}/".Replace("\\", "/"),
            FileExtension = fileExtension,
            ContentType = file.ContentType ?? "application/octet-stream",
            FileSize = file.Size,
            SessionId = Guid.NewGuid(),
            CreatedDate = now,
            ModifiedDate = now,
            CreatedBy = userId,
            ModifiedBy = userId,
            IsActive = true,
            Status = 1
        };
    }




    public async Task<FileDinhKem> UploadFileAsync(IBrowserFile file, string subFolder, int userId)
    {
        try
        {
            // 1. Xác định đường dẫn tuyệt đối (wwwroot)
            var wwwRootPath = _env.WebRootPath;
            if (string.IsNullOrEmpty(wwwRootPath))
                wwwRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var relativePath = Path.Combine("uploads", subFolder);
            var physicalPath = Path.Combine(wwwRootPath, relativePath);

            if (!Directory.Exists(physicalPath)) Directory.CreateDirectory(physicalPath);

            // 2. Chuẩn bị thông tin file
            var fileExtension = Path.GetExtension(file.Name);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var fullPath = Path.Combine(physicalPath, uniqueFileName);

            // 3. Lưu file vật lý (Mở stream không giới hạn loại file)
            // Tăng maxAllowedSize lên 50MB để thoải mái đính kèm
            using (var stream = file.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024))
            {
                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await stream.CopyToAsync(fileStream);
                }
            }

            // 4. Kiểm tra file đã tồn tại trên đĩa chưa trước khi tạo DB record
            if (!File.Exists(fullPath))
                throw new Exception("Lỗi: File vật lý chưa được ghi thành công vào server.");

            // 5. Tạo Object trả về (Chưa lưu DB tại đây để dùng chung Transaction của trang)
            return new FileDinhKem
            {
                TenFileGoc = file.Name,
                TenFile = uniqueFileName,
                DuongDanFile = $"/{relativePath}/".Replace("\\", "/"),
                FileExtension = fileExtension,
                ContentType = file.ContentType ?? "application/octet-stream",
                FileSize = file.Size,
                SessionId = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                CreatedBy = userId,
                ModifiedBy = userId,
                IsActive = true,
                Status = 1
            };
        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi tại FileService: {ex.Message}");
        }
    }
    public async Task<bool> DeleteFileAsync(int fileId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var file = await context.FileDinhKems.FindAsync(fileId);
        if (file == null) return false;

        // Xóa file vật lý
        var physicalPath = Path.Combine(_env.WebRootPath, file.DuongDanFile.TrimStart('/'), file.TenFile);
        if (File.Exists(physicalPath)) File.Delete(physicalPath);

        // Xóa DB
        context.FileDinhKems.Remove(file);
        return await context.SaveChangesAsync() > 0;
    }
}