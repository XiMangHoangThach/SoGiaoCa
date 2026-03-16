using Microsoft.AspNetCore.Components.Forms;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;

public class NhiemVuModel
{
    public int? CongViecChuanHoaId { get; set; }
    public string NoiDung { get; set; } = "";
    public double KetQua { get; set; } = 100;
    public string? GhiChu { get; set; }
    public bool IsDefault { get; set; }

    // Chứa các file đã lưu thành công trong Database (Chip màu xanh)
    public List<DinhKemGiaoViec> SavedFiles { get; set; } = new();

    // Chứa các file vừa mới chọn, đang chờ để bấm "Lưu" (Chip màu vàng)
    public List<IBrowserFile> PendingFiles { get; set; } = new();
}