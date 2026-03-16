namespace SoGiaoCa.Domain.Shared;
public static class GiaoViecStatus
{
    public const string Draft = "Draft";           // Nháp
    public const string Released = "Released";     // Đã giao (Công nhân thấy)
    public const string InProgress = "InProgress"; // Đang thực hiện
    public const string Completed = "Completed";   // Đã hoàn thành
    public const string Cancelled = "Cancelled";   // Đã hủy
}