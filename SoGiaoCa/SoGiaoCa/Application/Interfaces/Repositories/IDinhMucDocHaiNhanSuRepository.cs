using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface IDinhMucDocHaiNhanSuRepository
{
    Task<List<DinhMucDocHaiNhanSu>> GetAllAsync(CancellationToken ct);
    Task<DinhMucDocHaiNhanSu> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> UpsertAsync(DinhMucDocHaiNhanSu entity, CancellationToken ct);
    Task<bool> DeleteAsync(int id, CancellationToken ct);
}