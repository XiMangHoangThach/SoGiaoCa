using System.ComponentModel;

namespace SoGiaoCa.Domain.Enums
{

    public enum Sex : byte
    {
        Unknown = 0,
        Male = 1,
        Female = 2,
        Other = 3
    }
    public enum LoaiHinhAnCa : byte
    {
        TaiNhaAn = 1,    // Người lao động di chuyển đến nhà ăn
        SuatAnTaiCho = 2 // Suất ăn được đưa đến tận vị trí trực
    }
    public enum VaiTroEnum
    {
        [Description("Không xác định")]
        None = 0,

        [Description("Trưởng Phòng")]
        TruongPhong = 1,

        [Description("Phó Phòng")]
        PhoPhong = 2,

        [Description("Trưởng Nhóm")]
        TruongNhom = 3,

        [Description("Nhân Viên")]
        NhanVien = 4,

        [Description("Thư Ký")]
        ThuKy = 5
        // ... Thêm các vai trò khác của bạn
    }
}
