namespace SoGiaoCa.Application.DTOs.KipTruc;
using System.ComponentModel.DataAnnotations;

public class KipTrucFormModel : BaseFormModel
{
    [Required(ErrorMessage = "Mã Kíp không được để trống.")]
    public string MaKip { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên Kíp không được để trống.")]
    public string TenKip { get; set; } = string.Empty;

    public DateTime? NgayBatDauChuKy { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn Quy tắc xoay ca.")]
    public int? QuyTacXoayCaId { get; set; }

    public string MoTa { get; set; } = string.Empty;
}