using SoGiaoCa.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;



public class KipTrucRepository : IKipTrucRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public KipTrucRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<KipTruc>> GetAllAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.KipTrucs
                             .Where(x => x.Status != 20) // Loại bỏ bản ghi đã xóa mềm
                             .OrderByDescending(x => x.CreatedDate)
                             .ToListAsync();
    }

    public async Task<List<KipTruc>> GetAllWithDetailsAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        // Include QuyTacXoayCa để lấy tên quy tắc hiển thị ở Manager
        return await context.KipTrucs
                             .Include(x => x.QuyTacXoayCa)
                             .Where(x => x.Status != 20)
                             .OrderByDescending(x => x.CreatedDate)
                             .AsNoTracking()
                             .ToListAsync();
    }

    public async Task<KipTruc?> GetByIdAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.KipTrucs
                             .Include(x => x.QuyTacXoayCa)
                             .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task AddAsync(KipTruc entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        await context.KipTrucs.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public void Update(KipTruc entity)
    {
        // Lưu ý: Với Factory, việc Update cần được thực hiện trong cùng một context session
        // Ở đây ta định nghĩa logic để Service gọi SaveChanges sau khi gán giá trị
    }

    public async Task DeleteAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.KipTrucs.FindAsync(id);
        if (entity != null)
        {
            // Xóa logic: Chuyển Status về 20 (hoặc theo quy định xóa mềm của bạn)
            entity.Status = 20;
            entity.IsActive = false;
            await context.SaveChangesAsync();
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        // Phương thức này thường dùng khi bạn thực hiện Update ở tầng Service 
        // và muốn commit thủ công thông qua context.
        // Tuy nhiên với IDbContextFactory, tốt nhất là xử lý Save ngay trong mỗi hàm Repo.
        return 0;
    }
}