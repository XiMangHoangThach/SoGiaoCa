namespace SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;


public class ChamCongAnCaGiaoViecViewModel
{
    public int NhanSuId { get; set; }
    public string MaNhanVien { get; set; }
    public string HoTen { get; set; }
    public bool IsDiLam { get; set; } = true; // Mặc định là đi làm để nhập liệu nhanh
    public bool IsAnCa { get; set; } = true;
    public bool IsTrucThay { get; set; }
    public int? NhanSuGocId { get; set; }
    public int? ViTriId { get; set; }

    // Loại công: 1: Ca 1, 2: Ca 2, 3: Ca 3, 4: Công khoán
    public int LoaiCongId { get; set; } = 1;

    public List<GiaoViecViewModel> DanhSachViec { get; set; } = new();
}