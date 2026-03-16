namespace SoGiaoCa.Application.DTOs.Person;
public class PersonViewModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string GioiTinh { get; set; } = string.Empty; // Hiển thị dưới dạng chuỗi
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int Tuoi { get; set; } // Dùng Computed Property GetAge
    public string NoiSinh { get; set; } = string.Empty; // Tên nơi sinh (từ FK)
    public string NgayTao { get; set; } = string.Empty; // Từ BaseEntity
}