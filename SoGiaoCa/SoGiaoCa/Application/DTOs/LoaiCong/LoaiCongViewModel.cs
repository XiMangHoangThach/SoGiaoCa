namespace SoGiaoCa.Application.DTOs.LoaiCong
{
    public class LoaiCongViewModel
    {
        public int Id { get; set; }
        public string Ten { get; set; }
        public string MaCa { get; set; }
        public double HeSoQuyDoiCong { get; set; }
        public int ThuTuHienThi { get; set; }
        public bool IsDiLam { get; set; }
        // Trường BaseEntity cần thiết cho View
        public bool IsActive { get; set; }
        public string TrangThaiText { get; set; }
        public string Description { get; set; }
    }
}
