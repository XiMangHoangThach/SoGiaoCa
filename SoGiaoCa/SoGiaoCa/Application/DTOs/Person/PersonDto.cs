namespace SoGiaoCa.Application.DTOs.Person;
public class PersonDto
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string? TitleName { get; set; } // Tên chức danh từ bảng Title
    public int? OrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public string TenViTri { get; set; }
}