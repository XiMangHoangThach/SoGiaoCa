using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.CauHinhCa
{
    public class CauHinhCaFormModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Mã ca là bắt buộc.")]
        [StringLength(50)]
        public string MaCa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên ca là bắt buộc.")]
        public string TenCa { get; set; } = string.Empty;

        // Dùng TimeSpan để lưu giờ giấc chính xác
        [Required(ErrorMessage = "Giờ bắt đầu là bắt buộc.")]
        public TimeSpan? GioBatDau { get; set; }

        [Required(ErrorMessage = "Giờ kết thúc là bắt buộc.")]
        public TimeSpan? GioKetThuc { get; set; }

        // Thứ tự để hiển thị trên lịch/bảng
        public int ThuTu { get; set; } = 1;

        // Các trường BaseSgcEntity (CreatedBy, ModifiedBy, Status, etc.)
        public int UserId { get; set; }
        public Guid SessionId { get; set; }
        // Giả định IsActive được ánh xạ từ Status (Status = 1 là Active)
        public bool? IsActive { get; set; } = true;
        public short Status { get; set; }
    }
}
