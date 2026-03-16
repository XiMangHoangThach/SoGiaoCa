using SoGiaoCa.Application.DTOs.ViTriCongTac;

namespace SoGiaoCa.Application.DTOs.DangKyDocHai;

public class DangKyLinhDocHaiDto
{
    public string KyTinhLuong { get; set; }
    public int? SelectedViTriId { get; set; }
    public string TenViTri { get; set; } = string.Empty;
    // Sử dụng ViewModel bạn đã có
    public List<ViTriCongTacViewModel> DanhSachViTri { get; set; } = new();

    public List<NhanSuLinhDocHaiDto> Rows { get; set; } = new();

    public decimal TongQuyDinhMucNhom => Rows.Sum(x => x.TongTienDinhMuc);
    public decimal TongTienDangKyNhom => Rows.Sum(x => x.TongTienDangKyThucTe);
    public bool IsHopLe => TongTienDangKyNhom <= TongQuyDinhMucNhom;
}