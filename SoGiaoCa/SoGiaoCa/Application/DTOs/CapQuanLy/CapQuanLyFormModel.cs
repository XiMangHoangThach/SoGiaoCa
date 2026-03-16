using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.CapQuanLy;
public class CapQuanLyFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên cấp quản lý không được để trống")]
    [StringLength(100, ErrorMessage = "Tên không quá 100 ký tự")]
    public string TenCapQuanLy { get; set; } = string.Empty;

    [Required(ErrorMessage = "Giá trị cấp là bắt buộc")]
    [Range(1, 100, ErrorMessage = "Giá trị cấp phải từ 1 đến 100")]
    public byte GiaTriCap { get; set; }

    public string? Description { get; set; }
    public bool? IsActive { get; set; } = true;

    // Audit fields
    public int UserId { get; set; }
    public Guid SessionId { get; set; }
}