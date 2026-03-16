using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SoGiaoCa.Application.DTOs.CongViecChuanHoa;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;


public class CongViecChuanHoaRepository : ICongViecChuanHoaRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public CongViecChuanHoaRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<CongViecChuanHoaViewModel>> GetViewModelsAsync()
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.CongViecChuanHoas
            .Where(x => x.IsActive)
            .Select(x => new CongViecChuanHoaViewModel
            {
                Id = x.Id,
                NoiDung = x.NoiDung,
                SoLuongViTriApDung = x.CongViecChuanHoaViTriCongTacs.Count(), // Đếm số record con
                CreatedDate = x.CreatedDate,
                IsActive = x.IsActive
            })
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<CongViecChuanHoaFormModel> GetFormModelAsync(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var entity = await context.CongViecChuanHoas
            .Include(x => x.CongViecChuanHoaViTriCongTacs)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (entity == null) return new CongViecChuanHoaFormModel();

        return new CongViecChuanHoaFormModel
        {
            Id = entity.Id,
            NoiDung = entity.NoiDung,
            ChiTietViTri = entity.CongViecChuanHoaViTriCongTacs.Select(x => new CongViecChuanHoaViTriConfigModel
            {
                ViTriCongTacId = x.ViTriCongTacId,
                IsMacDinhGiaoCa = x.IsMacDinhGiaoCa,
                IsMacDinhGiaoViec = x.IsMacDinhGiaoViec,
                NoiDung = x.NoiDung
            }).ToList()
        };
    }

    public async Task<bool> SaveAsync(CongViecChuanHoaFormModel model, int userId)
    {
        using var context = _contextFactory.CreateDbContext();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            CongViecChuanHoa entity;
            if (model.Id == 0)
            {
                entity = new CongViecChuanHoa
                {
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    SessionId=model.SessionId,
                    
                   
                };
                context.CongViecChuanHoas.Add(entity);
            }
            else
            {
                entity = await context.CongViecChuanHoas.FindAsync(model.Id);
                if (entity == null) return false;
                entity.ModifiedBy = userId;
                entity.ModifiedDate = DateTime.Now;
                entity.SessionId = model.SessionId;

                // Xóa chi tiết cũ để add lại (Cách đơn giản nhất cho Master-Detail update)
                var oldDetails = await context.CongViecChuanHoaViTriCongTacs
                                    .Where(x => x.CongViecId == model.Id).ToListAsync();
                context.CongViecChuanHoaViTriCongTacs.RemoveRange(oldDetails);
            }

            // Update Master Data
            entity.NoiDung = model.NoiDung;
            await context.SaveChangesAsync(); // Để lấy ID mới nếu là Add
            


            // Insert New Details
            if (model.ChiTietViTri != null && model.ChiTietViTri.Any())
            {
                var newDetails = model.ChiTietViTri.Select(x => new CongViecChuanHoaViTriCongTac
                {
                    CongViecId = entity.Id,
                    ViTriCongTacId = x.ViTriCongTacId,
                    NoiDung = string.IsNullOrEmpty(x.NoiDung) ? entity.NoiDung : x.NoiDung,
                    IsMacDinhGiaoCa = x.IsMacDinhGiaoCa,
                    IsMacDinhGiaoViec = x.IsMacDinhGiaoViec,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    SessionId=model.SessionId,
                    IsActive = true
                }).ToList();

                context.CongViecChuanHoaViTriCongTacs.AddRange(newDetails);
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            // THÊM ĐOẠN NÀY ĐỂ DEBUG
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"LỖI SAVE: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"INNER EXCEPTION: {ex.InnerException.Message}");
            }
            Console.WriteLine($"STACK TRACE: {ex.StackTrace}");
            Console.WriteLine("--------------------------------------------------");

            await transaction.RollbackAsync();

            // Nếu đang dev, bạn có thể tạm thời throw ex; để app văng lỗi ra màn hình cho dễ nhìn
            throw;
        }
    }

    // ... Implement các hàm Delete và GetStatistics (tương tự câu trả lời trước) ...
    public async Task<List<WorkStatisticDto>> GetStatisticsAsync(string searchTerm)
    {
        using var context = _contextFactory.CreateDbContext();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<WorkStatisticDto>();

        // Tìm kiếm trong bảng Công việc chuẩn hóa
        // Dùng ToLower và Contains để tìm kiếm gần đúng
        return await context.CongViecChuanHoas
            .Where(x => x.IsActive && x.NoiDung.ToLower().Contains(searchTerm.ToLower()))
            .Select(x => new WorkStatisticDto
            {
                Id = x.Id, // Đảm bảo gán đúng vào CongViecId để UI nhận diện được
                NoiDung = x.NoiDung
            })
            .Take(20) // Giới hạn 10 kết quả để tối ưu tốc độ
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var context = _contextFactory.CreateDbContext();
        var item = await context.CongViecChuanHoas.FindAsync(id);
        if (item == null) return false;
        item.IsActive = false;
        await context.SaveChangesAsync();
        return true;
    }
}