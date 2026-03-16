namespace SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;

public class OrganizationTitlePerson
{
    public int Id { get; set; }
    public int OrganizationTitleId { get; set; }
    public int PersonId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    // Thông tin Tổ chức & Chức danh
    public int OrganizationId { get; set; }
    public string OrganizationName { get; set; }
    public int TitleId { get; set; }
    public string TitleName { get; set; }

    // Quan trọng: Chuỗi gộp để tìm kiếm (không dấu, viết thường)
    // Ví dụ: "le thanh long ban tong giam doc nhan vien"
    public string SearchContent { get; set; }
    public int UserId { get; set; }
}




