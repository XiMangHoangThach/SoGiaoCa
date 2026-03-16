using SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface IChamCongAnCaGiaoViecRepository
{
    Task<bool> SaveIntegrationDataAsync(List<ChamCongAnCaGiaoViecViewModel> data, int userId, int caId, DateTime ngayTruc);
}