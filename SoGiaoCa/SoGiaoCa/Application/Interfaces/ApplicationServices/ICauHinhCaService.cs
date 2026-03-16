using SoGiaoCa.Application.DTOs.CauHinhCa;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface ICauHinhCaService
    {
        Task<List<CauHinhCaViewModel>> GetActiveAsync();
        Task<CauHinhCaFormModel?> GetByIdAsync(int id);
        Task<int> SaveAsync(CauHinhCaFormModel model);
        Task SoftDeleteAsync(int id, int? UserId, short softDeleteStatusCode = 20);
    }
}
