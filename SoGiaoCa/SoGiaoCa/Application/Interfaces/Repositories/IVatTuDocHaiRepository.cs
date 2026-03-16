using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface IVatTuDocHaiRepository
{
    Task<List<DanhMucVatTuDocHai>> GetByTimeAsync(int thang, int nam, CancellationToken ct);
    Task<DanhMucVatTuDocHai> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> UpsertAsync(DanhMucVatTuDocHai entity, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
    Task<bool> AddRangeAsync(List<DanhMucVatTuDocHai> entities, CancellationToken ct);
}