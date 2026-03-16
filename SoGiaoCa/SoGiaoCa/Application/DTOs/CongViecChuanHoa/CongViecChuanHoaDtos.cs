namespace SoGiaoCa.Application.DTOs.CongViecChuanHoa
{

    // DTO hiển thị trên lưới dữ liệu (Manager)

    public class CongViecChuanHoaViewModel
    {
        public int Id { get; set; }
        public string NoiDung { get; set; }
        public int SoLuongViTriApDung { get; set; } // Đếm số vị trí được cấu hình
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }

    // DTO dùng cho Form nhập liệu (Add/Edit)
    public class CongViecChuanHoaFormModel
    {
        public int Id { get; set; }
        public string NoiDung { get; set; }
        public bool IsActive { get; set; }
        public Guid SessionId { get; set; }

        // Danh sách chi tiết cấu hình theo vị trí
        public List<CongViecChuanHoaViTriConfigModel> ChiTietViTri { get; set; } = new();
    }

    public class CongViecChuanHoaViTriConfigModel
    {
        public int? ViTriCongTacId { get; set; }
        public string TenViTri { get; set; } // Để hiển thị UI
        public bool IsMacDinhGiaoViec { get; set; }
        public bool IsMacDinhGiaoCa { get; set; }
        public string NoiDung { get; set; } // Nội dung override nếu cần
    }

    // DTO thống kê gợi ý
    public class WorkStatisticDto
    {
        public int Id { get; set; }
        public string NoiDung { get; set; }
        public int TanSuat { get; set; }
        public string Nguon { get; set; } // GiaoCa/GiaoViec
    }
}