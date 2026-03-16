using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;
// Implementation
public class VatTuDocHaiRepository : IVatTuDocHaiRepository
{
    private readonly IDbContextFactory<SGCDbContext> _dbFactory;
    public VatTuDocHaiRepository(IDbContextFactory<SGCDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<DanhMucVatTuDocHai>> GetByTimeAsync(int thang, int nam, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        return await context.DanhMucVatTuDocHais
            .Where(x => x.Thang == thang && x.Nam == nam && x.IsActive == true)
            .AsNoTracking().ToListAsync(ct);
    }

    public async Task<DanhMucVatTuDocHai> GetByIdAsync(int id, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        return await context.DanhMucVatTuDocHais.FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<bool> UpsertAsync(DanhMucVatTuDocHai entity, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        if (entity.Id > 0) context.DanhMucVatTuDocHais.Update(entity);
        else context.DanhMucVatTuDocHais.Add(entity);
        return await context.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        var item = await context.DanhMucVatTuDocHais.FindAsync(new object[] { id }, ct);
        if (item == null) return false;
        item.IsActive = false;
        return await context.SaveChangesAsync(ct) > 0;
    }

    public async Task<bool> AddRangeAsync(List<DanhMucVatTuDocHai> entities, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        await context.DanhMucVatTuDocHais.AddRangeAsync(entities, ct);
        return await context.SaveChangesAsync(ct) > 0;
    }
}