using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.DanhMucVatTuDocHai;

public class VatTuDocHaiDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã vật tư không được để trống")]
    [StringLength(50, ErrorMessage = "Mã quá dài")]
    public string? MaVatTu { get; set; }

    [Required(ErrorMessage = "Tên vật tư không được để trống")]
    [StringLength(100, ErrorMessage = "Tên quá dài")]
    public string? TenVatTu { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn đơn vị tính")]
    public int? DonViTinh { get; set; }

    public string? TenDonViTinh { get; set; } // Chỉ dùng để hiển thị trên Table

    [Range(0, 1000000000, ErrorMessage = "Đơn giá không hợp lệ")]
    public decimal DonGia { get; set; }
    public int Thang { get; set; }
    public int Nam { get; set; }
    public Guid? SessionId { get; set; }

    public string? Description { get; set; }
}