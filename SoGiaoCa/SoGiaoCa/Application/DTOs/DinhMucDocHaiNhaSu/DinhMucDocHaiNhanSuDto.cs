using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.DinhMucDocHaiNhaSu;

public class DinhMucDocHaiNhanSuDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn nhân sự")]
    public int? CaNhanId { get; set; }

    public string? TenNhanSu { get; set; } // Lấy từ MasterCache
    public  string? ChucDanhDonVi { get; set; }
    [Required(ErrorMessage = "Mức hưởng không được để trống")]
    public int? MucHuongDocHai { get; set; }

    [Range(0, 1000000000, ErrorMessage = "Đơn giá không hợp lệ")]
    public decimal? DonGia { get; set; }

    public string? Description { get; set; }
}