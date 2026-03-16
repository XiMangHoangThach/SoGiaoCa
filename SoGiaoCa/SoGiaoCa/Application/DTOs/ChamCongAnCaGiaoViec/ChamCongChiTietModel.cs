using Microsoft.AspNetCore.Components.Forms;
using SoGiaoCa.Application.DTOs.CongViecChuanHoa;

namespace SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;
public class ChamCongChiTietModel
{
    public int ViTriCongTacId { get; set; }
    public string TenViTri { get; set; } = "";
    public int NhanSuId { get; set; }
    public string HoTen { get; set; } = "";
    public bool IsPresent { get; set; }
    public bool IsAnCa { get; set; }
    public int LoaiCongId { get; set; }
    public string GhiChuNghi { get; set; } = "";
    public List<NhiemVuModel> DanhSachNhiemVu { get; set; } = new();
    public bool ShowCongViecMacDinh { get; set; }
    public bool IsLamThay { get; set; }
    public string TempTaskContent { get; set; } = "";
    public List<WorkStatisticDto> PersonalSuggestions { get; set; } = new();
    public bool IsSelectedForQuickTask { get; set; }
    public override string ToString() => HoTen;
    public List<IBrowserFile> Files { get; set; } = new();
}