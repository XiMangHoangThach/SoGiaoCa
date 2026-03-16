namespace SoGiaoCa.Application.DTOs.ChamCongGiaoViec;

public class GiaoViecDto
{
    // Danh sách ID nhân sự thực tế đi làm được chọn để giao việc
    public List<int> SelectedPersonIds { get; set; } = new();

    // Nội dung công việc (Từ giọng nói hoặc nhập tay)
    public string NoiDung { get; set; } = string.Empty;

    // ID từ bảng CongViecChuanHoa_ViTriCongTac (Nếu chọn từ gợi ý)
    public int? CongViecChuanId { get; set; }

    public DateTime? ThoiHanHoanThanh { get; set; }

    // ID người giao (Thường là UserId đang đăng nhập)
    public int NguoiGiaoId { get; set; }
}