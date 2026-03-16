using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;

public class GiaoCaRepository : IGiaoCaRepository
{
    private readonly IDbContextFactory<SGCDbContext> _dbFactory;
    public GiaoCaRepository(IDbContextFactory<SGCDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<GiaoViec>> GetGiaoViecsByNgayAndCaAsync(DateTime ngay, int caId, int? viTriId, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        var query = context.GiaoViecs.AsNoTracking()
            .Where(x => x.NgayGiaoViec.Date == ngay.Date && x.CaId == caId);

        if (viTriId.HasValue && viTriId > 0)
            query = query.Where(x => x.ViTriCongTacId == viTriId);

        return await query.ToListAsync(ct);
    }

    public async Task<List<GiaoCaVanDeTonDong>> GetTonDongChuaXongAsync(int viTriId, CancellationToken ct)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        return await context.GiaoCaVanDeTonDongs.AsNoTracking()
            .Where(x => x.TrangThaiXuLy == "TonDong" && x.GiaoCa.ViTriCongTacId == viTriId)
            .ToListAsync(ct);
    }
}