namespace SoGiaoCa.Application.DTOs.ChamCongGiaoViec;
public class GiaoViecRequest
{
    public List<int> SelectedPersonIds { get; set; } = new();
    public string NoiDung { get; set; }
    public int? CongViecChuanId { get; set; }
    public bool IsNhiemVuChung { get; set; }
}