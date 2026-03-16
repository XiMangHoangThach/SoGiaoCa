namespace SoGiaoCa.Domain.Entities;

using SoGiaoCa.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// ===================================
// 1. LỚP CƠ SỞ (BASE ENTITIES)
// ===================================

public abstract class BaseEntity
{
  

    public Guid SessionId { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public Int16 Status        { get; set; } = 1;
    public bool IsActive { get; set; } = true;
    public int CreatedBy { get; set; }
    public int ModifiedBy { get; set; }
    public string? Description { get; set; }
    public void UpdateTimestamp()
    {
        ModifiedDate = DateTime.UtcNow;
    }
    protected BaseEntity()
    {
        CreatedDate = DateTime.UtcNow;
        ModifiedDate = DateTime.UtcNow;
        Status = 1;
        IsActive = true;
    }


}

public abstract class BaseSgcEntity : BaseEntity
{
    
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
}

// ===================================
// 2. SCHEMA ORGs (TỔ CHỨC VÀ NHÂN SỰ)
// ===================================

//// 1. Bảng Tổ chức
//[Table("Organization", Schema = "ORGs")]
//public class Organization : BaseEntity
//{
//    [Key]
//    public int Id { get; set; }
//    [Required(ErrorMessage = "Vui lòng nhập tên tổ chức")]
//    [MaxLength(100)]
//    public string? Name { get; set; }
//    [Required(ErrorMessage = "Vui lòng nhập tên đầy đủ")]
//    [MaxLength(200)]
//    public string? FullName { get; set; }
//    [MaxLength(300)]
//    public string? Address { get; set; }
//    [MaxLength(20)]
//    public string? PhoneNumber { get; set; }
//    [MaxLength(20)]
//    public string? TaxIdentificationNumber { get; set; }
//    [MaxLength(20)]
//    public string? Fax { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
//    public DateTime? StartDate { get; set; }
//    public DateTime? EndDate { get; set; }
//    public int? ParentId { get; set; }
//    /// <summary>
//    /// = /id cha + /id con/
//    /// </summary>
//    /// 
//    [MaxLength(50)]
//    public string? TreeUri { get; set; }

//    public int? Level { get; set; }
//    public Organization? Parent { get; set; }    // Navigation
//    public List<Organization>? Children { get; set; }

//}

//// 2. Bảng Chức danh
//[Table("Title", Schema = "ORGs")]
//public class Title : BaseEntity
//{
//    [Key]
//    public int Id { get; set; }
//    [Required(ErrorMessage = "Vui lòng nhập tên chức danh")]
//    [MaxLength(100)]
//    public string? Name { get; set; } 
//}

//// 3. Bảng Tổ chức - Chức danh
//[Table("OrganizationTitle", Schema = "ORGs")]
//public class OrganizationTitle : BaseEntity
//{
//    [Key]
//    public int Id { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn tổ chức")]
//    [Column("OrganizationId")]
//    public int OrganizationId { get; set; }
  
//    public Organization? Organization { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn chức danh")]
//    public int TitleId { get; set; }
  
//    public Title? Title { get; set; }
//    public byte? Level { get; set; } = 6;

//    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
//    public DateTime? StartDate { get; set; }
//    public DateTime? EndDate { get; set; }

//}

//// 4. Bảng Cá nhân (Nhân sự)
//[Table("Person", Schema = "ORGs")]
//public class Person : BaseEntity
//{
//    [Key]
//    public int Id { get; set; }
//    [Required(ErrorMessage = "Vui lòng nhập tên")]
//    [MaxLength(10)]
//    public string FirstName { get; set; }
//    [MaxLength(50)]
//    [Required(ErrorMessage = "Vui lòng nhập họ")]
//    public string FamilyName { get; set; }
//    public DateTime? DateOfBirth { get; set; }
//    [MaxLength(20)]
//    public string IdNumber { get; set; }
//    [MaxLength(100)]
//    public string Email { get; set; }
//    [MaxLength(20)]
//    public string PhoneNumber { get; set; }
//    public int? UserId { get; set; }
//    // Computed Property
//    public string FullName => $"{FamilyName} {FirstName}";
//    [Required(ErrorMessage = "Vui lòng chọn giới tính")]
//    public Sex Sex { get; set; }
//    public int? BirthPlaceId { get; set; }

//    // Constructor
//    public Person() { }

//    // Methods
//    public int GetAge()
//    {
//        var today = DateTime.Today;
//        var age = today.Year - DateOfBirth.Value.Year;
//        if (DateOfBirth.Value.Date > today.AddYears(-age)) age--;
//        return age;
//    }

//    public override string ToString()
//    {
//        return $"{FullName} ({Email})";
//    }


//    // Navigation Properties
//    public ICollection<OrganizationTitlePerson> OrganizationTitlePeople { get; set; }
//    public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
//    public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
//    public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
//    public ICollection<DuLieuRavaoCongTy> DuLieuRavaoCongTyThos { get; set; }
//    public ICollection<GiaoCa> GiaoCaGiver { get; set; }
//    public ICollection<GiaoCa> GiaoCaReceiver { get; set; }
//    public ICollection<GiaoViec> GiaoViecGiver { get; set; }
//    public ICollection<GiaoViec> GiaoViecReceiver { get; set; }
//    public ICollection<PhieuXinNghiPhep> PhieuXinNghiPhepRequests { get; set; }
//    public ICollection<PhieuXinNghiPhep> PhieuXinNghiPhepApprovers { get; set; }
//    public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
//    public ICollection<DinhMucDocHaiNhanSu> DinhMucDocHaiNhanSus { get; set; }
//    public ICollection<LinhDocHai> LinhDocHais { get; set; }
//    public ICollection<PersonViTriCongTacVaiTro> PersonViTriCongTacVaiTros { get; set; } // Mới
//}

public class DataReturn
{
    public bool Success { get; set; }
    public string Message { get; set; }
}


//// 5. Bảng Quan hệ Chức danh - Cá nhân
//[Table("OrganizationTitlePerson", Schema = "ORGs")]
//public class OrganizationTitlePerson : BaseEntity
//{
//    [Key]
//    public int Id { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn cá nhân")]
//    public int PersonId { get; set; }


//    public Person? Person { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn tổ chức chức danh")]
//    [Column("OrganizationTitleId")]
//    public int OrganizationTitleId { get; set; }

//    public OrganizationTitle? OrganizationTitle { get; set; }
//    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
//    public DateTime? StartDate { get; set; }
//    public DateTime? EndDate { get; set; }

//}

// ===================================
// 3. SCHEMA SGCs (SỔ GIAO CA & CHẤM CÔNG)
// ===================================

// 6. Bảng Cấu hình Ca
[Table("CauHinhCa", Schema = "SGCs")]
public class CauHinhCa : BaseSgcEntity
{
   
    [StringLength(50)]
    public string MaCa { get; set; }
    public string TenCa { get; set; }
    public TimeSpan GioBatDau { get; set; }
    public TimeSpan GioKetThuc { get; set; }
    public int ThuTu { get; set; }

    // Navigation Properties
    public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
    public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
    public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
    public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
    public ICollection<GiaoCa> GiaoCaGivers { get; set; }
    public ICollection<GiaoCa> GiaoCaReceivers { get; set; }
}

// MỚI: Bảng Loại Công
[Table("LoaiCong", Schema = "SGCs")]
public class LoaiCong : BaseSgcEntity
{
       public string Ten { get; set; }
    public double HeSoQuyDoiCong { get; set; }
    public bool IsDiLam { get; set; }

    // Navigation Properties
    public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
}
[Table("VaiTro", Schema = "SGCs")]
public class VaiTro : BaseSgcEntity // Kế thừa BaseEntity để có ID, Audit Fields
{
  
    [Required]
    [StringLength(100)]
    public string TenVaiTro { get; set; } // Ví dụ: Thành viên, Trưởng nhóm, Quản lý
    public string MaVaiTro { get; set; }
    // Navigation property (Nếu cần)
    public ICollection<PersonViTriCongTacKipTrucVaiTro> PersonViTriCongTacVaiTros { get; set; } = new List<PersonViTriCongTacKipTrucVaiTro>();
}
[Table("CapQuanLy", Schema = "SGCs")]
public class CapQuanLy : BaseSgcEntity // Kế thừa BaseEntity
{
    [Required]
    [StringLength(100)]
    public string TenCapQuanLy { get; set; } // Ví dụ: Cấp 1 (Nhóm), Cấp 2 (Bộ phận), Cấp 3 (Phòng)

    public byte GiaTriCap { get; set; } // Giá trị số, ví dụ: 1, 2, 3

    // Navigation property (Nếu cần)
    public ICollection<PersonViTriCongTacKipTrucVaiTro> PersonViTriCongTacVaiTros { get; set; } = new List<PersonViTriCongTacKipTrucVaiTro>();
}


// MỚI: Bảng Nhân sự - Vị trí Công tác - Vai trò
[Table("PersonViTriCongTacKipTrucVaiTro", Schema = "SGCs")]
public class PersonViTriCongTacKipTrucVaiTro : BaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public int PersonId { get; set; } // FK
    public int ViTriCongTacId { get; set; } // FK
    public byte DoUuTien { get; set; }


    public int VaiTroId { get; set; }
    public int CapQuanLyId { get; set; } 

    // Navigation Properties
    //public Person Person { get; set; }
    public ViTriCongTac ViTriCongTac { get; set; }
    public VaiTro VaiTro { get; set; }
    public CapQuanLy CapQuanLy { get; set; }

    // Khóa ngoại trỏ đến bảng KipTruc
    public int? KipTrucId { get; set; }

    // THUỘC TÍNH ĐIỀU HƯỚNG (Đây là cái bạn đang thiếu)
    [ForeignKey("KipTrucId")]
    public virtual KipTruc? KipTruc { get; set; }
}

// 7. Bảng Vị trí Công tác
[Table("ViTriCongTac", Schema = "SGCs")]
public class ViTriCongTac : BaseSgcEntity
{
   
    public string TenViTri { get; set; }
    public int ToChucId { get; set; } // FK

    // Navigation Properties

    //public Organization? Organization { get; set; }
    public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
    public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
    public ICollection<GiaoCa> GiaoCas { get; set; }
    public ICollection<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
    public ICollection<PersonViTriCongTacKipTrucVaiTro> PersonViTriCongTacVaiTros { get; set; } // Mới
    public ICollection<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; } // Mới
}

// 8. Bảng Lịch trực Mặc định
[Table("LichTrucMacDinh", Schema = "SGCs")]
public class LichTrucMacDinh : BaseSgcEntity
{
   
    public DateTime NgayApDung { get; set; }
    public int MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
    public int NhanSuId { get; set; } // FK
    public int ViTriCongTacId { get; set; } // FK
    [StringLength(50)]
    public string MaKipTruc { get; set; } // Thuộc tính này không có trong DBML mới, nhưng giữ lại từ code cũ

    public int KipTrucId { get; set; }
    // Navigation Properties
    [ForeignKey("MaCaId")]
    public CauHinhCa CauHinhCa { get; set; }

    //public Person NhanSu { get; set; }
    public ViTriCongTac ViTriCongTac { get; set; }
}

// 9. Bảng Lịch trực Thực tế
[Table("LichTrucThucTe", Schema = "SGCs")]
public class LichTrucThucTe : BaseSgcEntity
{

    public DateTime NgayTruc { get; set; }
    public int MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
    public int NhanSuThucTeId { get; set; } // FK
    public int ViTriCongTacId { get; set; } // FK

    // Navigation Properties
    [ForeignKey("MaCaId")]
    public CauHinhCa CauHinhCa { get; set; }

    //public Person NhanSuThucTe { get; set; }
    [ForeignKey("ViTriCongTacId")]
    public ViTriCongTac ViTriCongTac { get; set; }
}

// 10. Bảng Dữ liệu Chấm công
[Table("DuLieuChamCong", Schema = "SGCs")]
public class DuLieuChamCong : BaseSgcEntity
{
  
    public int NhanSuId { get; set; } // FK
    public DateTime NgayChamCong { get; set; }
    public int? MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
    public DateTime? ThoiGianVao { get; set; }
    public DateTime? ThoiGianRa { get; set; }
    public int? LoaiCongId { get; set; } // FK Mới

    // Navigation Properties
    [ForeignKey("MaCaId")]
    public CauHinhCa CauHinhCa { get; set; }

    //public Person NhanSu { get; set; }
    [ForeignKey("LoaiCongId")]
    public LoaiCong LoaiCong { get; set; }
}

// 11. Bảng Dữ liệu Ra vào Công ty (Thô)
[Table("DuLieuRavaoCongTy", Schema = "SGCs")]
public class DuLieuRavaoCongTy : BaseSgcEntity
{
    public int? CaNhanId { get; set; } // FK
    public DateTime? ThoiGian { get; set; }
    [StringLength(10)]
    public string LoaiRaVao { get; set; }
    public int? ViTriID { get; set; }

    // Navigation Properties

    //public Person CaNhan { get; set; }
}

// 12. Bảng Giao Ca Chính
[Table("GiaoCa", Schema = "SGCs")]
public class GiaoCa : BaseSgcEntity
{
    public DateTime NgayGiaoCa { get; set; }
    public int CaGiaoId { get; set; } // FK (Đã sửa từ MaCaGiao string sang int CaGiaoId)
    public int CaNhanId { get; set; } // FK (Đã sửa từ MaCaNhan string sang int CaNhanId)
    public int KipGiaoId { get; set; }
    public int KipNhanId { get; set; }
    public int NguoiGiaoId { get; set; } // FK
    public int? NguoiNhanId { get; set; } // FK
    public int ViTriCongTacId { get; set; } // FK
    [StringLength(50)]
    public string TrangThaiGiaoCa { get; set; } = "ChuaNhanCa";
    public DateTime? ThoiGianGiao { get; set; } // Thuộc tính này không có trong DBML mới, nhưng giữ lại từ code cũ
    public DateTime? ThoiGianNhan { get; set; }
    // Navigation Properties
    [ForeignKey("CaGiaoId")]
    public CauHinhCa CaGiao { get; set; }
    [ForeignKey("CaNhanId")]
    public CauHinhCa CaNhan { get; set; }
   
    //public Person NguoiGiao { get; set; }
 
    //public Person NguoiNhan { get; set; }
    public ViTriCongTac ViTriCongTac { get; set; }
    public ICollection<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; }
    //public ICollection<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
    [InverseProperty("GiaoCa")]
    public ICollection<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; } // Mới
    [InverseProperty("GiaoCaGoc")]
    public virtual ICollection<GiaoCaVanDeTonDong> TonDongGoc { get; set; }
    public ICollection<LichSuGiaoCa> LichSuGiaoCas { get; set; } // Mới
}

// MỚI: Bảng Lịch sử Giao Ca
[Table("LichSuGiaoCa", Schema = "SGCs")]
public class LichSuGiaoCa : BaseSgcEntity
{    public int GiaoCaId { get; set; } // FK
    public int TrangThaiTiepNhan { get; set; } // 1: tiếp nhận, 0: trả lại
    [StringLength(500)]
    public string GhiChu { get; set; }

    // Navigation Properties
    public GiaoCa GiaoCa { get; set; }
}

// 13. Bảng Hoạt động trong Ca
[Table("GiaoCa_HoatDongTrongCa", Schema = "SGCs")]
public class GiaoCaHoatDongTrongCa : BaseSgcEntity
{
    public int GiaoCaId { get; set; } // FK
    public int? CongViecId { get; set; } // FK (Mới)
    [Column(TypeName = "nvarchar(max)")]
    public string NoiDungHoatDong { get; set; }
    public double TyLeHoanThanh { get; set; } // (Mới)

    // Navigation Properties
    [ForeignKey("GiaoCaId")]
    public virtual GiaoCa GiaoCa { get; set; }

    [ForeignKey("CongViecId")]
    public virtual CongViecChuanHoa CongViecChuanHoa { get; set; }
}

// 14. Bảng Giao Việc
[Table("GiaoViec", Schema = "SGCs")]
public class GiaoViec : BaseSgcEntity
{
    public int NguoiGiaoId { get; set; } // FK
    public int? NguoiThucHienId { get; set; } // FK
    public int? CongViecId { get; set; } // FK Mới: Liên kết đến CongViecChuanHoa_ViTriCongTac
    [Column(TypeName = "nvarchar(max)")]
    public string NoiDungGiaoViec { get; set; }
    public DateTime? ThoiHanHoanThanh { get; set; }
    public double? TyLeHoanThanh { get; set; }
    [StringLength(50)]
    public string TrangThaiXacNhanViec { get; set; } = "ChuaThucHien";
    [StringLength(50)]
    public string TrangThaiGiaoViec { get; set; } = "Đã giao việc";
    public DateTime? GioBatDau { get; set; }
    public DateTime? GioKetThuc { get; set; }

    public DateTime NgayGiaoViec { get; set; } // Chỉ lấy phần Date
    public int CaId { get; set; }
    public int ViTriCongTacId { get; set; }

    [ForeignKey("CaId")]
    public virtual CauHinhCa CauHinhCa { get; set; }

    [ForeignKey("ViTriCongTacId")]
    public virtual ViTriCongTac ViTriCongTac { get; set; }

    // Navigation Properties

    //public Person NguoiGiao { get; set; }

    //public Person NguoiThucHien { get; set; }
    [ForeignKey("CongViecId")]
    public CongViecChuanHoaViTriCongTac CongViecChuanHoaViTriCongTac { get; set; }
    //public ICollection<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
    public ICollection<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; } // Mới
}

// MỚI: Bảng Công Việc Chuẩn hóa
[Table("CongViecChuanHoa", Schema = "SGCs")]
public class CongViecChuanHoa : BaseSgcEntity
{
    [StringLength(500)]
    public string NoiDung { get; set; }

    // Navigation Properties
    public ICollection<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; }
    public ICollection<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; } // Liên kết ngược
}

// MỚI: Bảng Công Việc Chuẩn hóa - Vị trí Công tác
[Table("CongViecChuanHoa_ViTriCongTac", Schema = "SGCs")]
public class CongViecChuanHoaViTriCongTac : BaseSgcEntity
{
    [Column("CongViecChuanHoaId")]
    public int? CongViecId { get; set; } // FK
    public int? STT { get; set; }
    public int? ViTriCongTacId { get; set; } // FK
    [StringLength(500)]
    public string NoiDung { get; set; }
    // TÁCH BIỆT HAI NGHIỆP VỤ
    public bool IsMacDinhGiaoCa { get; set; } = false; // Mặc định hiện trong sổ giao ca
    public bool IsMacDinhGiaoViec { get; set; } = false; // Mặc định hiện trong sổ giao việc
    // Navigation Properties
    [ForeignKey("CongViecId")]
    public CongViecChuanHoa CongViecChuanHoa { get; set; }
    public ViTriCongTac ViTriCongTac { get; set; }
    public ICollection<GiaoViec> GiaoViecs { get; set; }
    public ICollection<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; }
}

// MỚI: Bảng File Đính Kèm
[Table("FileDinhKem", Schema = "SGCs")]
public class FileDinhKem : BaseSgcEntity
{
    [StringLength(500)]
    public string DuongDanFile { get; set; }
    public string TenFileGoc { get; set; }
    [StringLength(100)]
    public string TenFile { get; set; }
    [StringLength(50)]
    public string FileExtension { get; set; }
    public long FileSize { get; set; }
    public string ContentType { get; set; }

    // Navigation Properties
    public ICollection<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; }
    public ICollection<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; }
}

// MỚI: Bảng Đính Kèm - Giao Việc
[Table("DinhKem_GiaoViec", Schema = "SGCs")]
public class DinhKemGiaoViec : BaseSgcEntity
{
    public int IdFileDinhKem { get; set; } // FK
    public int IdGiaoViec { get; set; } // FK

    // Navigation Properties
    [ForeignKey("IdFileDinhKem")]
    public FileDinhKem FileDinhKem { get; set; }
    [ForeignKey("IdGiaoViec")]
    public GiaoViec GiaoViec { get; set; }
}

//// 15. Bảng Liên kết Giao ca - Giao việc
//[Table("LienKet_GiaoCa_GiaoViec", Schema = "SGCs")]
//public class LienKetGiaoCaGiaoViec : BaseSgcEntity
//{
//    public int GiaoCaId { get; set; } // FK
//    public int GiaoViecId { get; set; } // FK

//    // Navigation Properties
//    public GiaoCa GiaoCa { get; set; }
//    public GiaoViec GiaoViec { get; set; }
//}

// 16. Bảng Vấn đề Tồn đọng (Đã đổi tên)


[Table("GiaoCa_VanDeTonDong", Schema = "SGCs")]
public class GiaoCaVanDeTonDong : BaseSgcEntity
{
    public int GiaoCaId { get; set; } // Phiếu giao ca HIỆN TẠI đang quản lý vấn đề này

    // --- CỘT CẦN THÊM 1 ---
    public int? GiaoCaGocId { get; set; } // ID của phiếu giao ca ĐẦU TIÊN phát sinh vấn đề

    public int? CongViecId { get; set; }

    [StringLength(500)]
    public string NoiDungTonDong { get; set; }

    public int MucDoKhan { get; set; }

    [StringLength(50)]
    public string TrangThaiXuLy { get; set; } = "TonDong"; // "TonDong", "HoanThanh", "HuyBo"

    public int? GiaoCaGiaiQuyetId { get; set; }

    // --- CỘT CẦN THÊM 2 ---
    public string KetQuaXuLy { get; set; } // Ghi chú lại kết quả khi bấm "Hoàn thành"

    // Navigation Properties
    [ForeignKey("GiaoCaId")]
    public virtual GiaoCa GiaoCa { get; set; }

    [ForeignKey("GiaoCaGocId")]
    public virtual GiaoCa GiaoCaGoc { get; set; } // Liên kết để lấy Ngày/Ca gốc

    [ForeignKey("CongViecId")]
    public virtual CongViecChuanHoaViTriCongTac CongViecChuanHoaViTriCongTac { get; set; }

    public virtual ICollection<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; }
}

// MỚI: Bảng Đính Kèm - Vấn đề Tồn đọng
[Table("DinhKem_VanDeTonDong", Schema = "SGCs")]
public class DinhKemVanDeTonDong : BaseSgcEntity
{
    public int IdFileDinhKem { get; set; } // FK
    public int IdVanDeTonDong { get; set; } // FK

    // Navigation Properties
    [ForeignKey("IdFileDinhKem")]
    public FileDinhKem FileDinhKem { get; set; }
    [ForeignKey("IdVanDeTonDong")]
    public GiaoCaVanDeTonDong GiaoCaVanDeTonDong { get; set; }
}
[Table("DinhKem_GiaoCaHoatDong", Schema = "SGCs")]
public class DinhKemGiaoCaHoatDong : BaseSgcEntity
{
    public int IdFileDinhKem { get; set; } // FK
    public int IdGiaoCaHoatDong { get; set; } // FK

    // Navigation Properties
    [ForeignKey("IdFileDinhKem")]
    public FileDinhKem FileDinhKem { get; set; }
    [ForeignKey("IdGiaoCaHoatDong")]
    public GiaoCaHoatDongTrongCa GiaoCaHoatDong { get; set; }
}


// 17. Bảng Phiếu xin Nghỉ phép
[Table("PhieuXinNghiPhep", Schema = "SGCs")]
public class PhieuXinNghiPhep : BaseSgcEntity
{
    public int? NguoiXinNghiId { get; set; } // FK
    public int? NguoiPheDuyetId { get; set; } // FK
    public DateTime? TuNgay { get; set; }
    public DateTime? DenNgay { get; set; }
    [StringLength(300)]
    public string LyDoNghi { get; set; }
    [StringLength(50)]
    public string TrangThai { get; set; }

    // Navigation Properties

    //public Person NguoiXinNghi { get; set; }

    //public Person NguoiPheDuyet { get; set; }
}

// 18. Bảng Nhà ăn Ca
[Table("NhaAnCa", Schema = "SGCs")]
public class NhaAnCa : BaseSgcEntity
{
    public string Ten { get; set; }
    public string DiaDiem { get; set; }
    public int? SoLuongSuatAnToiDa { get; set; }

    // Navigation Properties
    public ICollection<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
    public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
}

// 19. Bảng Vị trí Công tác - Nhà ăn Ca
[Table("ViTriCongTac_NhaAnCa", Schema = "SGCs")]
public class ViTriCongTacNhaAnCa : BaseSgcEntity
{
    public int? ViTriCongTacId { get; set; } // FK
    public int? NhaAnCaId { get; set; } // FK

    // Navigation Properties
    public ViTriCongTac ViTriCongTac { get; set; }
    public NhaAnCa NhaAnCa { get; set; }
    public LoaiHinhAnCa LoaiHinh { get; set; } = LoaiHinhAnCa.TaiNhaAn;
}

// 20. Bảng Đăng ký Ăn ca Chi tiết
[Table("DangKyAnCaChiTiet", Schema = "SGCs")]
public class DangKyAnCaChiTiet : BaseSgcEntity
{
    public int PersonId { get; set; } // FK
    public int? NhaAnId { get; set; } // FK
    public int MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
    public DateTime? NgayDangKy { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal ChiPhiAnCa { get; set; }
    public int SoSuatAn { get; set; } = 1;

    // Navigation Properties
    //public Person Person { get; set; }

    public NhaAnCa NhaAn { get; set; }
    [ForeignKey("MaCaId")]
    public CauHinhCa CauHinhCa { get; set; }
}

// 21. Bảng Danh mục Vật tư Độc hại
[Table("DanhMucVatTuDocHai", Schema = "SGCs")]
public class DanhMucVatTuDocHai : BaseSgcEntity
{
    [StringLength(50)]
    public string MaVatTu { get; set; }
    [StringLength(100)]
    public string TenVatTu { get; set; }
    public int? DonViTinh { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal DonGia { get; set; }
    // Thêm trường để quản lý theo kỳ
    public int Thang { get; set; }
    public int Nam { get; set; }
    // Navigation Properties
    public ICollection<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }
}

// 22. Bảng Định mức Độc hại theo Nhân sự
[Table("DinhMucDocHai_NhanSu", Schema = "SGCs")]
public class DinhMucDocHaiNhanSu : BaseSgcEntity
{
    public int? CaNhanId { get; set; } // FK
    public int? MucHuongDocHai { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal? DonGia { get; set; }

    // Navigation Properties

    //public Person CaNhan { get; set; }
}

// 23. Bảng Lĩnh Độc hại (Phiếu Quyết toán Tổng)
[Table("LinhDocHai", Schema = "SGCs")]
public class LinhDocHai : BaseSgcEntity
{
    [StringLength(7)]
    public string KyTinhLuong { get; set; }
    public int CaNhanId { get; set; } // FK
    public int? MucHuongDocHai { get; set; } // Không có trong DBML mới, nhưng giữ lại từ code cũ
    [Column(TypeName = "decimal(18, 0)")]
    public decimal SoNgayCongDocHaiThucTe { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal TongTienDuocHuong { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal TongTienHangDaLinh { get; set; }
    [Column(TypeName = "decimal(18, 0)")]
    public decimal TongTienHangConThuaThieu { get; set; }
    [StringLength(50)]
    public string TrangThaiQuyetToan { get; set; }
    public int ViTriLinhId { get; set; }
    [ForeignKey("ViTriLinhId")]
    public ViTriCongTac ViTriLinh { get; set; }
    // Navigation Properties

    //public Person CaNhan { get; set; }
    public ICollection<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }
}

// 24. Bảng Chi tiết Lĩnh Độc hại
[Table("ChiTiet_LinhDocHai", Schema = "SGCs")]
public class ChiTietLinhDocHai : BaseSgcEntity
{
    public int LinhDocHaiID { get; set; } // FK
    public int VatTuId { get; set; } // FK
    [Column(TypeName = "decimal(18, 0)")]
    public decimal SoLuong { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal DonGia { get; set; } // LƯU GIÁ TẠI THỜI ĐIỂM LĨNH (Snapshot)

    [Column(TypeName = "decimal(18, 0)")]
    public decimal ThanhTien { get; set; }

    // Navigation Properties
    [ForeignKey("LinhDocHaiID")]
    public LinhDocHai LinhDocHai { get; set; }
    [ForeignKey("VatTuId")]
    public DanhMucVatTuDocHai VatTu { get; set; }
}

[Table("KipTruc", Schema = "SGCs")]
public class KipTruc : BaseSgcEntity
{
    [StringLength(10)]
    public string MaKip { get; set; } // Ví dụ: KIP_A, KIP_B

    [StringLength(255)]
    public string TenKip { get; set; } // Ví dụ: Kíp A - Khối Vận hành
    public DateTime NgayBatDauChuKy { get; set; }
    public int? QuyTacXoayCaId { get; set; } // FK sang bảng QuyTacXoayCa
    // Navigation
    [ForeignKey("QuyTacXoayCaId")]
    public QuyTacXoayCa? QuyTacXoayCa { get; set; }
   
}

[Table("BuocXoayCa", Schema = "SGCs")]
public class BuocXoayCa : BaseSgcEntity
{
    public int QuyTacXoayCaId { get; set; }
    public int ThuTu { get; set; } // Thứ tự áp dụng trong chu kỳ

    // Số ngày liên tục áp dụng ca/nghỉ này (Ví dụ: 2 ngày làm Ca 1)
    public int SoNgayThucHien { get; set; }

    public int? MaCaId { get; set; } // FK tới CauHinhCa (NULL nếu là ngày nghỉ)
    public bool IsNgayNghi { get; set; } // True nếu bước này là ngày nghỉ

    // Navigation
    [ForeignKey("QuyTacXoayCaId")]
    public QuyTacXoayCa QuyTacXoayCa { get; set; }
    // public CauHinhCa CauHinhCa { get; set; } // Cần phải có Entity CauHinhCa
}

[Table("QuyTacXoayCa", Schema = "SGCs")]
public class QuyTacXoayCa : BaseSgcEntity
{
    [StringLength(50)]
    public string MaQuyTac { get; set; } // Ví dụ: 3K4C, VP_5D2N

    [StringLength(255)]
    public string TenQuyTac { get; set; }

    // Tổng số ngày trong chu kỳ xoay ca (Ví dụ: 7 ngày)
    public int SoNgayTrongChuKy { get; set; }

    // Navigation Property: Chi tiết các bước xoay ca
    public ICollection<BuocXoayCa> BuocXoayCas { get; set; }
}

