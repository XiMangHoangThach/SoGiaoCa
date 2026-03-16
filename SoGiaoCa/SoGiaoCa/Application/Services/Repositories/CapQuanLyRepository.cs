using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;
public class CapQuanLyRepository : ICapQuanLyRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public CapQuanLyRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<CapQuanLy>> GetAllActiveAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CapQuanLys
            .Where(x => x.Status != 20)
            .AsNoTracking()
            .OrderBy(x => x.GiaTriCap)
            .ToListAsync();
    }

    public async Task<CapQuanLy?> GetByIdAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.CapQuanLys.FindAsync(id);
    }

    public async Task AddAsync(CapQuanLy entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        await context.CapQuanLys.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CapQuanLy entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        context.CapQuanLys.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.CapQuanLys.FindAsync(id);
        if (entity != null)
        {
            entity.Status = 20;
            entity.IsActive = false;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = DateTime.Now;
            context.CapQuanLys.Update(entity);
            await context.SaveChangesAsync();
        }
    }
}