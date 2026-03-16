using SoGiaoCa.Application.DTOs.LoaiCong;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface ILoaiCongService
    {
        Task<List<LoaiCongViewModel>> GetAllActiveAsync();
        Task<LoaiCongFormModel> GetByIdAsync(int id);
        Task<LoaiCongFormModel> SaveAsync(LoaiCongFormModel model);
        Task SoftDeleteAsync(int id, int? userId);
    }
}
