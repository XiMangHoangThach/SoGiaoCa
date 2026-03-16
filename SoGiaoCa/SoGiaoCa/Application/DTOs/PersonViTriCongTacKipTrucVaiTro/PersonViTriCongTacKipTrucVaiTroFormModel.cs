using SoGiaoCa.Application.DTOs.Common; // Đảm bảo đúng namespace của BaseFormModel
using System;
using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;
public class PersonViTriCongTacKipTrucVaiTroFormModel : BaseFormModel
{
    [Required(ErrorMessage = "Vui lòng chọn Nhân viên.")]
    public int PersonId { get; set; }

    /// <summary>
    /// Thuộc tính bổ sung để hiển thị tên nhân viên lên Form/Dialog khi Edit
    /// Lấy dữ liệu từ IMasterDataCache
    /// </summary>
    public string? TenNhanVien { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn Vị trí công tác.")]
    public int ViTriCongTacId { get; set; }

    /// <summary>
    /// ⭐️ Bổ sung trường Kíp trực để khớp với Database Migration mới
    /// Để int? (Nullable) vì có thể có nhân sự không thuộc kíp nào
    /// </summary>
    public int? KipTrucId { get; set; }

    [Required(ErrorMessage = "Vai trò không được để trống.")]
    public int VaiTroId { get; set; }

    [Required(ErrorMessage = "Cấp quản lý không được để trống.")]
    public int CapQuanLyId { get; set; }

    [Required(ErrorMessage = "Độ ưu tiên là bắt buộc.")]
    [Range(1, byte.MaxValue, ErrorMessage = "Độ ưu tiên phải từ 1 đến 255.")]
    public byte DoUuTien { get; set; } = 1;

    [StringLength(255, ErrorMessage = "Mô tả không được vượt quá 255 ký tự.")]
    public string? Description { get; set; }

    // Audit/Session data - Sẽ được gán từ SgcManagerBase
    public int UserId { get; set; }
    public Guid SessionId { get; set; }
}