namespace SoGiaoCa.Application.DTOs.Common
{
    public class LookupDto
    {
        public int Id { get; set; }
        public string Ten { get; set; } = string.Empty;
        // Có thể thêm một trường mô tả ngắn nếu cần
        public string? MoTa { get; set; }
    }
}
