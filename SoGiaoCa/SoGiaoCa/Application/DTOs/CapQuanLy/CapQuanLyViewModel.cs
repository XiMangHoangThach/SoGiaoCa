namespace SoGiaoCa.Application.DTOs.CapQuanLy;
public class CapQuanLyViewModel
{
    public int Id { get; set; }
    public string TenCapQuanLy { get; set; } = string.Empty;
    public byte GiaTriCap { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}