using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.NhaAnCa;
// DTO dùng cho Form nhập liệu (Thêm/Sửa)
public class NhaAnCaFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên nhà ăn không được để trống")]
    [StringLength(100, ErrorMessage = "Tên không quá 100 ký tự")]
    public string Ten { get; set; } = string.Empty;

    [Required(ErrorMessage = "Địa điểm không được để trống")]
    public string DiaDiem { get; set; } = string.Empty;

    public int? SoLuongSuatAnToiDa { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Bổ sung các trường để nhận dữ liệu từ Base của Manager
    public int CreatedBy { get; set; }
    public int ModifiedBy { get; set; }
    public Guid SessionId { get; set; }
}