namespace SoGiaoCa.Application.DTOs.ViTriCongTac
{
    public class ViTriCongTacViewModel
    {
        public int Id { get; set; }
        public string TenViTri { get; set; } = string.Empty;
        public int? ToChucId { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int DoUuTien { get; set; }
        // Các thuộc tính bổ sung cho giao diện (không có trong Entity)
        public string TenToChuc { get; set; } = string.Empty; // Tên Tổ chức (từ Organization)
        public string TrangThai { get; set; } = string.Empty; // Hoạt động/Ngưng hoạt động
    }
}
