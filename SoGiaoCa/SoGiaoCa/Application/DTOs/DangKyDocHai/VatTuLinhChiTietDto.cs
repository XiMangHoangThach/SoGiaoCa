namespace SoGiaoCa.Application.DTOs.DangKyDocHai;

public class VatTuLinhChiTietDto
{
    public int VatTuId { get; set; }
    public string TenVatTu { get; set; }
    public decimal DonGiaSnapshot { get; set; }
    public decimal SoLuong { get; set; }
    public decimal ThanhTien => SoLuong * DonGiaSnapshot;
}