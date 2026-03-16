using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;

public class NhaAnCaRepository : INhaAnCaRepository
{
    private readonly SGCDbContext _context;

    public NhaAnCaRepository(SGCDbContext context)
    {
        _context = context;
    }

    public async Task<List<NhaAnCa>> GetAllAsync()
    {
        // Sử dụng AsNoTracking để tối ưu hiệu suất cho việc hiển thị danh sách
        return await _context.NhaAnCas
                             .AsNoTracking()
                             .OrderByDescending(x => x.Id)
                             .ToListAsync();
    }

    public async Task<NhaAnCa?> GetByIdAsync(int id)
    {
        return await _context.NhaAnCas.FindAsync(id);
    }

    public async Task AddAsync(NhaAnCa entity)
    {
        await _context.NhaAnCas.AddAsync(entity);
    }

    public void Update(NhaAnCa entity)
    {
        _context.NhaAnCas.Update(entity);
    }

    public void Delete(NhaAnCa entity)
    {
        _context.NhaAnCas.Remove(entity);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}