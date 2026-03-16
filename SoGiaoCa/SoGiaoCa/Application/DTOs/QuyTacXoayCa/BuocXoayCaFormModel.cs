using System.ComponentModel.DataAnnotations;

namespace SoGiaoCa.Application.DTOs.QuyTacXoayCa;

public class BuocXoayCaFormModel
{
    public int Id { get; set; }
    public int ThuTu { get; set; }
    public int SoNgayThucHien { get; set; }
    public int? MaCaId { get; set; } // Khóa ngoại tới CauHinhCa
    public bool IsNgayNghi { get; set; }
}