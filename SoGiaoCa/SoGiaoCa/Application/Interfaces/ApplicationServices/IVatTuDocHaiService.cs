using SoGiaoCa.Application.DTOs.DanhMucVatTuDocHai;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface IVatTuDocHaiService
{
    // Tham số: thang, nam, cancellationToken
    Task<List<VatTuDocHaiDto>> GetListAsync(int thang, int nam, CancellationToken ct = default);

    // Tham số: dto, userId (int), gid (string), cancellationToken
    Task<bool> SaveAsync(VatTuDocHaiDto dto, int userId, string gid, CancellationToken ct = default);

    // Tham số: id, cancellationToken
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    // Tham số: toThang, toNam, userId (int), gid (string), cancellationToken
    Task<bool> CopyFromLastMonthAsync(int toThang, int toNam, int userId, string gid, CancellationToken ct = default);
}