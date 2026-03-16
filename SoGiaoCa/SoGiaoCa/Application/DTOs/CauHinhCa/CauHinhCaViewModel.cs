namespace SoGiaoCa.Application.DTOs.CauHinhCa
{
    public class CauHinhCaViewModel
    {
        public int Id { get; set; }
        public string MaCa { get; set; } = string.Empty;
        public string TenCa { get; set; } = string.Empty;

        // Format thời gian hiển thị
        public string KhoangThoiGian => $"{GioBatDau:hh\\:mm} - {GioKetThuc:hh\\:mm}";

        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public int ThuTu { get; set; }
        public short Status { get; set; }

        // Giả định trạng thái được lấy từ Status
        public bool IsActive { get; set; }
        public string TrangThaiText => IsActive ? "Hoạt động" : "Ngừng hoạt động";
    }
}
