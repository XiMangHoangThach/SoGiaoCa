using SoGiaoCa.Application.DTOs.VaiTro;
using SoGiaoCa.Application.DTOs.VaiTrol;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;
public interface IVaiTroService
{
    Task<List<VaiTroViewModel>> GetActiveAsync();
    Task<VaiTroFormModel?> GetByIdForEditAsync(int id);
    Task SaveAsync(VaiTroFormModel model);
    Task SoftDeleteAsync(int id, int userId);
}