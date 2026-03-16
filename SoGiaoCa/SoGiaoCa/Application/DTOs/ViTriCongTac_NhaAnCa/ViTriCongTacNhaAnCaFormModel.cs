namespace SoGiaoCa.Application.DTOs.ViTriCongTac_NhaAnCa;

using System.ComponentModel.DataAnnotations;
public class ViTriCongTacNhaAnCaFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn Vị trí công tác")]
    public int? ViTriCongTacId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn Nhà ăn")]
    public int? NhaAnCaId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại hình ăn")]
    public byte LoaiHinh { get; set; } = 1; // 1: Đến nhà ăn, 2: Ăn tại chỗ

    public int CreatedBy { get; set; }
    public int ModifiedBy { get; set; }
    public Guid SessionId { get; set; }
}