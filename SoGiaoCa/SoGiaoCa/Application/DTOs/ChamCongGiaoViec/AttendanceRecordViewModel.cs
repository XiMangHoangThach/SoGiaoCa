using SoGiaoCa.Application.DTOs.NhiemVuTrongCa;
using SoGiaoCa.Application.DTOs.Person;

namespace SoGiaoCa.Application.DTOs.ChamCongGiaoViec;

public class AttendanceRecordViewModel
{
    public int PersonId { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public string TenViTri { get; set; } = string.Empty;
    public int ViTriId { get; set; }

    // Trạng thái chấm công
    public bool IsDiLam { get; set; } = true;
    public bool IsThayCa { get; set; } = false;

    // Liên kết với bảng LoaiCong (SGCs)
    public int? LoaiCongId { get; set; }
    public string? TenLoaiCong { get; set; }

    // Đăng ký ăn ca
    public bool IsDangKyAnCa { get; set; } = true;
    public int? NhaAnId { get; set; }

    public string? GhiChu { get; set; }
}