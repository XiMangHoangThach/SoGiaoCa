namespace SoGiaoCa.Application.DTOs.LichTrucMacDinh;

public class LichTrucMacDinhViewModel
{
    public int Id { get; set; }
    public DateTime NgayApDung { get; set; }

    // Thuộc tính hỗ trợ hiển thị nhanh trên bảng MudTable
    public string NgayApDungText => NgayApDung.ToString("dd/MM/yyyy");
    public string ThuTrongTuan => NgayApDung.ToString("dddd", new System.Globalization.CultureInfo("vi-VN"));

    public int? MaCaId { get; set; }
    public string TenCa { get; set; } = string.Empty;

    public int NhanSuId { get; set; }
    public string TenNhanSu { get; set; } = string.Empty;

    // Thông tin tổ chức từ MasterCache
    public int OrganizationId { get; set; }
    public string TenDonVi { get; set; } = string.Empty;

    public int ViTriCongTacId { get; set; }
    public string TenViTri { get; set; } = string.Empty;

    // ⭐️ Đã sửa: Sử dụng KipTrucId (int) thay vì chỉ dùng chuỗi MaKipTruc
    public int? KipTrucId { get; set; }
    public string MaKipTruc { get; set; } = string.Empty; // Giữ lại nếu cần hiển thị mã ký hiệu (VD: "KIP_A")

    public string TenQuyTac { get; set; } = string.Empty;

    public bool IsActive { get; set; }
    public string? Description { get; set; }

    // Logic bổ trợ để tô màu dòng hoặc Chip trên giao diện
    public string ColorClass => MaCaId switch
    {
        1 => "blue-text",   // Ca 1 màu xanh
        2 => "orange-text", // Ca 2 màu cam
        3 => "red-text",    // Ca 3 màu đỏ
        _ => "grey-text"    // Nghỉ màu xám
    };
}