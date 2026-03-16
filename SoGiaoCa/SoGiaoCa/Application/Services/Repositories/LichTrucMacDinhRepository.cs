using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Infrastructure.Repositories;



public class LichTrucMacDinhRepository : ILichTrucMacDinhRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public LichTrucMacDinhRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // ⭐️ PHƯƠNG THỨC MỚI: Truy vấn lịch theo khoảng thời gian
    public async Task<IEnumerable<LichTrucMacDinh>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? viTriId = null, int? kipId = null)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var query = context.LichTrucMacDinhs
            .Include(x => x.ViTriCongTac)
            .Include(x => x.CauHinhCa)
            .Where(x => x.NgayApDung.Date >= startDate.Date
                     && x.NgayApDung.Date <= endDate.Date
                     && x.IsActive
                     && x.Status != 20)
            .AsQueryable();

        if (viTriId.HasValue && viTriId > 0)
            query = query.Where(x => x.ViTriCongTacId == viTriId);

        if (kipId.HasValue && kipId > 0)
            query = query.Where(x => x.KipTrucId == kipId);

        return await query
            .OrderBy(x => x.NgayApDung)
            .ThenBy(x => x.MaCaId)
            .AsNoTracking() // Tối ưu tốc độ cho việc chỉ đọc
            .ToListAsync();
    }

    public async Task<IEnumerable<LichTrucMacDinh>> GetAllWithDetailsAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.LichTrucMacDinhs
            .Include(x => x.ViTriCongTac)
            .Include(x => x.CauHinhCa)
            .Where(x => x.IsActive && x.Status != 20)
            .OrderByDescending(x => x.NgayApDung)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<LichTrucMacDinh?> GetByIdAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.LichTrucMacDinhs
            .Include(x => x.ViTriCongTac)
            .Include(x => x.CauHinhCa)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(LichTrucMacDinh entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        entity.IsActive = true;
        entity.CreatedDate = DateTime.Now;
        entity.ModifiedDate = DateTime.Now; // Đảm bảo ModifiedDate không null
        entity.Status = 1;

        await context.LichTrucMacDinhs.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<LichTrucMacDinh> entities)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var now = DateTime.Now;
        foreach (var item in entities)
        {
            item.IsActive = true;
            item.CreatedDate = now;
            item.ModifiedDate = now;
            item.Status = 1;
        }
        await context.LichTrucMacDinhs.AddRangeAsync(entities);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(LichTrucMacDinh entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        entity.ModifiedDate = DateTime.Now;
        context.LichTrucMacDinhs.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateSingleAsync(int id, int maCaId, string? description, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.LichTrucMacDinhs.FindAsync(id);
        if (entity != null)
        {
            entity.MaCaId = maCaId;
            entity.Description = description;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.Now;

            context.LichTrucMacDinhs.Update(entity);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteRangeAsync(int viTriId, int kipId, DateTime start, DateTime end)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        // Xóa vật lý các bản ghi cũ trước khi nạp lịch mới để tránh trùng lặp
        var items = await context.LichTrucMacDinhs
            .Where(x => x.ViTriCongTacId == viTriId
                     && x.KipTrucId == kipId
                     && x.NgayApDung.Date >= start.Date
                     && x.NgayApDung.Date <= end.Date)
            .ToListAsync();

        if (items.Any())
        {
            context.LichTrucMacDinhs.RemoveRange(items);
            await context.SaveChangesAsync();
        }
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.LichTrucMacDinhs.FindAsync(id);

        if (entity != null)
        {
            entity.IsActive = false;
            entity.Status = 20;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.Now;

            context.LichTrucMacDinhs.Update(entity);
            await context.SaveChangesAsync();
        }
    }

    public async Task DeleteAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.LichTrucMacDinhs.FindAsync(id);
        if (entity != null)
        {
            // Thực hiện xóa mềm
            entity.IsActive = false;
            entity.Status = 20;
            entity.ModifiedDate = DateTime.Now;
            await context.SaveChangesAsync();
        }
    }
}
