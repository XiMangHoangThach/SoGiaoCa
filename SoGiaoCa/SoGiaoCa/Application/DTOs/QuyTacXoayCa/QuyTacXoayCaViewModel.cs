namespace SoGiaoCa.Application.DTOs.QuyTacXoayCa;

public class QuyTacXoayCaViewModel
{
    public int Id { get; set; }
    public string MaQuyTac { get; set; } = string.Empty;
    public string TenQuyTac { get; set; } = string.Empty;
    public int SoNgayTrongChuKy { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}