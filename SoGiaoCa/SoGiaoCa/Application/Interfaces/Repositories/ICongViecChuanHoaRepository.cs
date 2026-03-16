using SoGiaoCa.Application.DTOs.CongViecChuanHoa;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface ICongViecChuanHoaRepository
{
    Task<List<CongViecChuanHoaViewModel>> GetViewModelsAsync();
    Task<CongViecChuanHoaFormModel> GetFormModelAsync(int id);
    Task<List<WorkStatisticDto>> GetStatisticsAsync(string searchTerm);
    Task<bool> SaveAsync(CongViecChuanHoaFormModel model, int userId);
    Task<bool> DeleteAsync(int id);
}