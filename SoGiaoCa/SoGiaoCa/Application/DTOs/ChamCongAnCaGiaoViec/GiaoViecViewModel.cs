namespace SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;

public class GiaoViecViewModel
{
    public int? CongViecChuanId { get; set; } // ID từ danh mục việc chuẩn (nếu có)
    public string NoiDung { get; set; }       // Nội dung công việc (nhập tay hoặc giọng nói)
}