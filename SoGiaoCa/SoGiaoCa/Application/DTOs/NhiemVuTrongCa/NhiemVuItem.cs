namespace SoGiaoCa.Application.DTOs.NhiemVuTrongCa
{
    public class NhiemVuItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string TenNhiemVu { get; set; }
        public bool IsBatBuoc { get; set; }
        public int? NhiemVuChuanHoaId { get; set; }
        public bool IsNewAssignment { get; set; } = false; // Cờ nhiệm vụ được giao hàng loạt

    }

}
