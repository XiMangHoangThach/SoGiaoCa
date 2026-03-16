namespace SoGiaoCa.Application.DTOs.ViTriCongTac_NhaAnCa;

public class ViTriCongTacNhaAnCaViewModel
{
    public int Id { get; set; }
    public int? ViTriCongTacId { get; set; }
    public string TenViTri { get; set; } = string.Empty;
    public int? NhaAnCaId { get; set; }
    public string TenNhaAn { get; set; } = string.Empty;

    // Thêm để hiển thị loại hình
    public byte LoaiHinh { get; set; }
    public string LoaiHinhText => LoaiHinh == 2 ? "Ăn tại chỗ (Trực máy)" : "Đến nhà ăn";
}