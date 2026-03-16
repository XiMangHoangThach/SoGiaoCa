using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;

public class QuyTacXoayCaRepository : IQuyTacXoayCaRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public QuyTacXoayCaRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<QuyTacXoayCa>> GetAllActiveAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.QuyTacXoayCas
            .Where(x => x.Status != 20) // Loại bỏ các bản ghi đã xóa mềm
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<QuyTacXoayCa?> GetByIdWithDetailsAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.QuyTacXoayCas
            .Include(x => x.BuocXoayCas)
            .FirstOrDefaultAsync(x => x.Id == id && x.Status != 20);
    }

    public async Task AddAsync(QuyTacXoayCa entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        await context.QuyTacXoayCas.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(QuyTacXoayCa entity)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        context.QuyTacXoayCas.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.QuyTacXoayCas.FindAsync(id);
        if (entity != null)
        {
            entity.Status = 20;
            entity.IsActive = false;
            entity.ModifiedBy = userId;
            entity.ModifiedDate = System.DateTime.Now;
            await context.SaveChangesAsync();
        }
    }
}