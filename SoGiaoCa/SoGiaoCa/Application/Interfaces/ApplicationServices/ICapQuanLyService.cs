using SoGiaoCa.Application.DTOs.CapQuanLy;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;
public interface ICapQuanLyService
{
    Task<List<CapQuanLyViewModel>> GetActiveAsync();
    Task<CapQuanLyFormModel?> GetByIdForEditAsync(int id);
    Task SaveAsync(CapQuanLyFormModel model);
    Task SoftDeleteAsync(int id, int userId);
}