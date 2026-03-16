using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.QuyTacXoayCa;

public class QuyTacXoayCaFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã quy tắc là bắt buộc")]
    public string MaQuyTac { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên quy tắc là bắt buộc")]
    public string TenQuyTac { get; set; } = string.Empty;

    public int SoNgayTrongChuKy { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Description { get; set; }

    // Danh sách các bước xoay ca (Detail)
    public List<BuocXoayCaFormModel> BuocXoayCas { get; set; } = new();

    public int UserId { get; set; }
    public Guid SessionId { get; set; }
}
