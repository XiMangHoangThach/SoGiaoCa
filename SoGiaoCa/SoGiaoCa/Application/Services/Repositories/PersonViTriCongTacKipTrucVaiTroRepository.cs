using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Infrastructure.Repositories;


public class PersonViTriCongTacKipTrucVaiTroRepository : IPersonViTriCongTacKipTrucVaiTroRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public PersonViTriCongTacKipTrucVaiTroRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    /// <summary>
    /// Lấy tất cả các bản ghi phân quyền đang hoạt động kèm thông tin danh mục nội bộ
    /// Đã bổ sung Include KipTruc
    /// </summary>
    public async Task<IEnumerable<PersonViTriCongTacKipTrucVaiTro>> GetAllWithDetailsAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.PersonViTriCongTacKipTrucVaiTros
                     .Include(e => e.ViTriCongTac)
                     .Include(e => e.VaiTro)
                     .Include(e => e.CapQuanLy)
                     .Include(e => e.KipTruc) // ⭐️ Bổ sung để lấy thông tin Kíp trực
                     .Where(e => e.IsActive && e.Status != 20)
                     .AsNoTracking()
                     .ToListAsync();
    }

    /// <summary>
    /// Lấy thông tin chi tiết một bản ghi theo Id phục vụ việc chỉnh sửa
    /// </summary>
    public async Task<PersonViTriCongTacKipTrucVaiTro?> GetByIdAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.PersonViTriCongTacKipTrucVaiTros
                     .Include(e => e.KipTruc) // Include thêm để check dữ liệu nếu cần
                     .FirstOrDefaultAsync(e => e.Id == id);
    }

    /// <summary>
    /// Thêm mới bản ghi và tự động lưu
    /// </summary>
    public async Task AddAsync(PersonViTriCongTacKipTrucVaiTro entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        // Đảm bảo các giá trị mặc định cho thực thể mới
        entity.IsActive = true;
        entity.Status = 1;
        entity.CreatedDate = DateTime.Now;
        entity.ModifiedDate = DateTime.Now;

        await context.PersonViTriCongTacKipTrucVaiTros.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Cập nhật bản ghi và tự động lưu
    /// </summary>
    public async Task UpdateAsync(PersonViTriCongTacKipTrucVaiTro entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        // Cập nhật thời gian chỉnh sửa
        entity.ModifiedDate = DateTime.Now;

        // Nếu entity có hàm UpdateTimestamp từ BaseEntity thì gọi ở đây
        // entity.UpdateTimestamp(); 

        context.PersonViTriCongTacKipTrucVaiTros.Update(entity);
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Xóa mềm bản ghi (Chuyển Status = 20)
    /// </summary>
    public async Task SoftDeleteAsync(int id, int? modifiedByUserId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var entity = await context.PersonViTriCongTacKipTrucVaiTros.FindAsync(id);
        if (entity != null)
        {
            entity.IsActive = false;
            entity.Status = 20; // Mã trạng thái xóa mềm theo quy ước dự án
            entity.ModifiedBy = modifiedByUserId ?? 0;
            entity.ModifiedDate = DateTime.Now;

            context.PersonViTriCongTacKipTrucVaiTros.Update(entity);
            await context.SaveChangesAsync();
        }
    }
}
