using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface IGiaoCaService
{
    Task<List<GiaoCaHoatDongTrongCa>> GetHoatDongThongKeAsync(DateTime ngay, int caId, int viTriId, CancellationToken ct);
    Task<List<GiaoCaVanDeTonDong>> GetTonDongKeThuaAsync(int viTriId, CancellationToken ct);
}