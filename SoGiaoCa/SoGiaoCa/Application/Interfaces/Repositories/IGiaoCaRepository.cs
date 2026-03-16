using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface IGiaoCaRepository
{
    Task<List<GiaoViec>> GetGiaoViecsByNgayAndCaAsync(DateTime ngay, int caId, int? viTriId, CancellationToken ct);
    Task<List<GiaoCaVanDeTonDong>> GetTonDongChuaXongAsync(int viTriId, CancellationToken ct);
}