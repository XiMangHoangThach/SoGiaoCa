using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories
{
    public class CauHinhCaRepository: ICauHinhCaRepository
    {
        private readonly SGCDbContext _context;

    public CauHinhCaRepository(SGCDbContext context)
    {
        _context = context;
    }

    public async Task<List<CauHinhCa>> GetAllActiveAsync()
    {
        // Lấy các ca đang hoạt động (Status != 20 là đã xóa mềm)
        return await _context.CauHinhCas
            .Where(x => x.Status != 20)
            .OrderBy(x => x.ThuTu)
            .ToListAsync();
    }

    public async Task<CauHinhCa?> GetByIdAsync(int id)
    {
        return await _context.CauHinhCas.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<CauHinhCa> AddAsync(CauHinhCa entity)
    {
        await _context.CauHinhCas.AddAsync(entity);
        return entity;
    }

    public Task<CauHinhCa> UpdateAsync(CauHinhCa entity)
    {
        _context.CauHinhCas.Update(entity);
        return Task.FromResult(entity);
    }

    public async Task<bool> IsMaCaUniqueAsync(string maCa, int id = 0)
    {
        // Kiểm tra Mã ca duy nhất (chỉ so sánh với các ca đang hoạt động Status=1)
        return await _context.CauHinhCas
            .AnyAsync(x => x.MaCa.Equals(maCa) && x.Id != id && x.Status == 1);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
    }
}
