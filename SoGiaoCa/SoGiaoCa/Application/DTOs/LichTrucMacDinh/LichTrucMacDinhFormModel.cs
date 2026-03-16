
namespace SoGiaoCa.Application.DTOs.LichTrucMacDinh;

using System.ComponentModel.DataAnnotations;


public class LichTrucMacDinhFormModel
{
    public int Id { get; set; }

    // --- Dùng cho cả 2 chế độ ---
    [Required(ErrorMessage = "Vui lòng chọn ngày áp dụng")]
    public DateTime? NgayApDung { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn vị trí công tác")]
    public int? ViTriCongTacId { get; set; }

    // --- Chế độ tạo hàng loạt (Id = 0) ---

    [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
    public DateTime? DenNgay { get; set; } = DateTime.Today.AddDays(30); // Mặc định tạo 1 tháng cho tiện

    [Required(ErrorMessage = "Vui lòng chọn kíp trực")]
    public int? KipTrucId { get; set; }

    // MaKipTruc có thể dùng để hiển thị Label hoặc lưu kèm nếu DB yêu cầu
    public string MaKipTruc { get; set; } = string.Empty;


    // --- Chế độ sửa đơn lẻ (Id > 0) ---

    // Khi sửa đơn lẻ thì mới cần chọn đích danh Ca trực và Nhân sự
    public int? MaCaId { get; set; }
    public int? NhanSuId { get; set; }

    // Thuộc tính bổ sung để hiển thị tên nhân sự trên Dialog khi sửa lẻ
    public string? TenNhanSu { get; set; }


    // --- Thông tin chung ---
    [StringLength(500, ErrorMessage = "Mô tả không quá 500 ký tự")]
    public string? Description { get; set; }

    public int UserId { get; set; }
    public Guid SessionId { get; set; }

    // Helper để UI biết đang ở chế độ nào
    public bool IsEditMode => Id > 0;
}