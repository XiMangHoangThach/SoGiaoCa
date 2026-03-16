using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.LoaiCong
{
    public class LoaiCongFormModel : BaseFormModel
    {
        // Trường ID của Entity Base (Bắt buộc cho Edit)
        public int Id { get; set; }

        // Trường nghiệp vụ
        [Required(ErrorMessage = "Tên loại công là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự.")]
        public string Ten { get; set; }

        [Required(ErrorMessage = "Hệ số quy đổi công là bắt buộc.")]
        [Range(0.0, 5.0, ErrorMessage = "Hệ số phải nhỏ hơn 5")]
        public double HeSoQuyDoiCong { get; set; }
        public bool? IsDiLam { get; set; }
        // Trường BaseEntity cần thiết cho FormModel

    }
}
