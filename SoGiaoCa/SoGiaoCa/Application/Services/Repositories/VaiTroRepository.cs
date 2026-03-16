using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;
public class VaiTroRepository : IVaiTroRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public VaiTroRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<VaiTro>> GetAllActiveAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.VaiTros
            .Where(x => x.Status != 20)
            .AsNoTracking()
            .OrderBy(x => x.TenVaiTro)
            .ToListAsync();
    }

    public async Task<VaiTro?> GetByIdAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.VaiTros.FindAsync(id);
    }

    public async Task AddAsync(VaiTro entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        await context.VaiTros.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(VaiTro entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        context.VaiTros.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.VaiTros.FindAsync(id);
        if (entity != null)
        {
            entity.Status = 20;
            entity.IsActive = false;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.Now;
            await context.SaveChangesAsync();
        }
    }
}
