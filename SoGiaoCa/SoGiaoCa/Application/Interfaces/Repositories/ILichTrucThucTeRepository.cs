using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Interfaces.Repositories;
public interface ILichTrucThucTeRepository : IGenericRepository<LichTrucThucTe>
{
    Task<List<LichTrucThucTe>> GetByDateAndCaAsync(DateTime date, int caId, SGCDbContext context);
}