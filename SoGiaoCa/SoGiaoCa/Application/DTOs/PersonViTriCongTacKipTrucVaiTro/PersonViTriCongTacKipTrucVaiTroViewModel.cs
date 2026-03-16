namespace SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;

public class PersonViTriCongTacKipTrucVaiTroViewModel
{
    public int Id { get; set; }
    public int PersonId { get; set; }

    // Lấy từ MasterCache
    public string TenNhanVien { get; set; } = string.Empty;
    public string TenDonVi { get; set; } = string.Empty;

    // Thông tin Kíp trực
    public int? KipTrucId { get; set; }
    public string TenKip { get; set; } = "Chưa gán kíp";

    // Thông tin Vị trí - Vai trò
    public int ViTriCongTacId { get; set; }
    public string TenViTri { get; set; } = string.Empty;

    public int VaiTroId { get; set; }
    public string TenVaiTro { get; set; } = string.Empty;

    public int CapQuanLyId { get; set; }
    public string TenCapQuanLy { get; set; } = string.Empty;

    public byte DoUuTien { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }
    public string NgayTaoText => CreatedDate.ToString("dd/MM/yyyy");
}