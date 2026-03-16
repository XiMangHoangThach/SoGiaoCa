using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;

public class ViTriCongTacNhaAnCaRepository : IViTriCongTacNhaAnCaRepository
{
    private readonly SGCDbContext _context;
    public ViTriCongTacNhaAnCaRepository(SGCDbContext context) => _context = context;

    public async Task<List<ViTriCongTacNhaAnCa>> GetAllWithIncludeAsync()
    {
        return await _context.ViTriCongTacNhaAnCas
            .Include(x => x.ViTriCongTac)
            .Include(x => x.NhaAnCa)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<ViTriCongTacNhaAnCa?> GetByIdAsync(int id) => await _context.ViTriCongTacNhaAnCas.FindAsync(id);

    public async Task AddAsync(ViTriCongTacNhaAnCa entity) => await _context.ViTriCongTacNhaAnCas.AddAsync(entity);

    public void Update(ViTriCongTacNhaAnCa entity) => _context.ViTriCongTacNhaAnCas.Update(entity);

    public void Delete(ViTriCongTacNhaAnCa entity) => _context.ViTriCongTacNhaAnCas.Remove(entity);

    public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
}