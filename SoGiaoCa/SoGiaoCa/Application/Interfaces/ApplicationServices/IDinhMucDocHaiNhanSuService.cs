using SoGiaoCa.Application.DTOs.DinhMucDocHaiNhaSu;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface IDinhMucDocHaiNhanSuService
{
    Task<List<DinhMucDocHaiNhanSuDto>> GetListAsync(CancellationToken ct = default);
    Task<bool> SaveAsync(DinhMucDocHaiNhanSuDto dto, int userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}