using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.ViTriCongTac
{
    public class ViTriCongTacFormModel
    {
        public int Id { get; set; } // 0 khi thêm mới
        [Required(ErrorMessage = "Tên Vị trí là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên Vị trí không được vượt quá 100 ký tự")]
        public string TenViTri { get; set; } = string.Empty;
        public int? ToChucId { get; set; }
        public int UserId { get; set; }
        public Guid SessionId { get; set; }       
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
