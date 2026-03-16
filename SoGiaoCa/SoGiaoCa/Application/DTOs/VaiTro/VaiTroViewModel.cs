namespace SoGiaoCa.Application.DTOs.VaiTrol;
public class VaiTroViewModel
{
    public int Id { get; set; }
    public string TenVaiTro { get; set; } = string.Empty;
    public string MaVaiTro { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}