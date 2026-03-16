namespace SoGiaoCa.Application.DTOs.DangKyDocHai;

public class NhanSuLinhDocHaiDto
{
    public int CaNhanId { get; set; }
    public string FullName { get; set; }
    public string TitleName { get; set; }

    // Định mức lấy từ DinhMucDocHai_NhanSu
    public decimal MucHuongDocHai { get; set; }
    public decimal DonGiaDinhMuc { get; set; }
    public decimal SoNgayCongDocHai { get; set; }
    public decimal TongTienDinhMuc => MucHuongDocHai * DonGiaDinhMuc * SoNgayCongDocHai;

    // Danh sách vật tư (số lượng nhập từ UI)
    public List<VatTuLinhChiTietDto> VatTuChiTiets { get; set; } = new();
    public decimal TongTienDangKyThucTe => VatTuChiTiets.Sum(v => v.ThanhTien);
    public decimal TienConLaiCaNhan => TongTienDinhMuc - TongTienDangKyThucTe;
}