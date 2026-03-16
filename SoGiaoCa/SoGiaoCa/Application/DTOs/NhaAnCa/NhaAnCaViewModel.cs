

namespace SoGiaoCa.Application.DTOs.NhaAnCa;
// DTO dùng để hiển thị trên danh sách bảng
public class NhaAnCaViewModel
{
    public int Id { get; set; }
    public string Ten { get; set; }
    public string DiaDiem { get; set; }
    public int? SoLuongSuatAnToiDa { get; set; }
    public bool IsActive { get; set; }

}