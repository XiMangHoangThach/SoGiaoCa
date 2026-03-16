using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;

public class DinhMucDocHaiNhanSuRepository : IDinhMucDocHaiNhanSuRepository
{
    private readonly IDbContextFactory<SGCDbContext> _dbFactory;
    public DinhMucDocHaiNhanSuRepository(IDbContextFactory<SGCDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<DinhMucDocHaiNhanSu>> GetAllAsync(CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        return await context.DinhMucDocHaiNhanSus.Where(x => x.IsActive == true).AsNoTracking().ToListAsync(ct);
    }

    public async Task<DinhMucDocHaiNhanSu> GetByIdAsync(int id, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        return await context.DinhMucDocHaiNhanSus.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> UpsertAsync(DinhMucDocHaiNhanSu entity, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        if (entity.Id > 0) context.DinhMucDocHaiNhanSus.Update(entity);
        else context.DinhMucDocHaiNhanSus.Add(entity);
        return await context.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        var item = await context.DinhMucDocHaiNhanSus.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        item.IsActive = false;
        return await context.SaveChangesAsync(ct) > 0;
    }
}