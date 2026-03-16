using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Application;


public class GiaoCaService : IGiaoCaService
{
    private readonly IGiaoCaRepository _repo;
    public GiaoCaService(IGiaoCaRepository repo) => _repo = repo;
   

    public async Task<List<GiaoCaHoatDongTrongCa>> GetHoatDongThongKeAsync(DateTime ngay, int caId, int viTriId, CancellationToken ct)
    {
        var listGv = await _repo.GetGiaoViecsByNgayAndCaAsync(ngay, caId, viTriId, ct);

        // Logic: Gom nhóm nội dung, tính trung bình % hoàn thành, gom tên nhân sự
        return listGv
            .Where(x => !string.IsNullOrWhiteSpace(x.NoiDungGiaoViec))
            .GroupBy(x => x.NoiDungGiaoViec.Trim())
            .Select(g => new GiaoCaHoatDongTrongCa
            {
                NoiDungHoatDong = g.Key,
                // Tính trung bình % hoàn thành từ các cá nhân (giả sử cột TyLeHoanThanh nằm trong GiaoViec)
                TyLeHoanThanh = (int)g.Average(x => x.TyLeHoanThanh ?? 100),
                // Gom danh sách tên (Dữ liệu tên lấy từ MasterCache sẽ thực hiện ở Component hoặc nạp sẵn ở DTO)
                Description = string.Join(", ", g.Select(x => x.NguoiThucHienId).Distinct())
            }).ToList();
    }

    // 1. Hàm nạp tồn đọng kế thừa (Chỉ lấy những việc chưa "HoanThanh")
    public Task<List<GiaoCaVanDeTonDong>> GetTonDongKeThuaAsync(int viTriId, CancellationToken ct)
         => _repo.GetTonDongChuaXongAsync(viTriId, ct);
}