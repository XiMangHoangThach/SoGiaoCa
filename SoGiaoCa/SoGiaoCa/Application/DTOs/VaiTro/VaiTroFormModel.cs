using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.VaiTro;
public class VaiTroFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên vai trò không được để trống")]
    [StringLength(100, ErrorMessage = "Tên vai trò không quá 100 ký tự")]
    public string TenVaiTro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã vai trò không được để trống")]
    public string MaVaiTro { get; set; } = string.Empty;

    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Audit fields
    public int UserId { get; set; }
    public Guid SessionId { get; set; }
}