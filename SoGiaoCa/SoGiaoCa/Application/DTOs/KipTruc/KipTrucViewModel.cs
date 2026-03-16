namespace SoGiaoCa.Application.DTOs.KipTruc;
public class KipTrucViewModel
{
    public int Id { get; set; }
    public string MaKip { get; set; } = string.Empty;
    public string TenKip { get; set; } = string.Empty;
    public DateTime NgayBatDauChuKy { get; set; }
    public int? QuyTacXoayCaId { get; set; }
    public string TenQuyTac { get; set; } = string.Empty; // Hiển thị tên quy tắc thay vì ID
    public bool IsActive { get; set; }
    public string TenTrangThai => IsActive ? "Hoạt động" : "Ngừng hoạt động";
    public string? Description { get; set; } 
}
