using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;
public class LichTrucThucTeRepository : GenericRepository<LichTrucThucTe>, ILichTrucThucTeRepository
{
    public LichTrucThucTeRepository(IDbContextFactory<SGCDbContext> factory) : base(factory) { }

    public async Task<List<LichTrucThucTe>> GetByDateAndCaAsync(DateTime date, int caId, SGCDbContext context)
    {
        return await context.LichTrucThucTes
            .Where(x => x.NgayTruc.Date == date.Date && x.MaCaId == caId)
            .ToListAsync();
    }
}