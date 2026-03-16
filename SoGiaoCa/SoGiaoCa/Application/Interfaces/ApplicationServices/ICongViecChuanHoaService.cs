using SoGiaoCa.Application.DTOs.CongViecChuanHoa;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;


public interface ICongViecChuanHoaService
{
    Task<List<CongViecChuanHoaViewModel>> GetAllAsync();
    Task<CongViecChuanHoaFormModel> GetByIdAsync(int id);
    Task<List<WorkStatisticDto>> GetSuggestionsAsync(string search);
    Task<bool> SaveAsync(CongViecChuanHoaFormModel model, int userId);
    Task<bool> DeleteAsync(int id);
    Task<List<ViTriCongTac>> GetViTriCongTacsAsync();
    Task<List<CongViecChuanHoaViTriCongTac>> GetByViTriAsync(int viTriId);
}