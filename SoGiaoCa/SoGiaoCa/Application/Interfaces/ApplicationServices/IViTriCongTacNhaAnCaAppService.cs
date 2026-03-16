using SoGiaoCa.Application.DTOs.ViTriCongTac_NhaAnCa;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;
public interface IViTriCongTacNhaAnCaAppService
{
    Task<List<ViTriCongTacNhaAnCaViewModel>> GetListAsync();
    Task<ViTriCongTacNhaAnCaFormModel> GetForEditAsync(int id);
    Task<bool> SaveAsync(ViTriCongTacNhaAnCaFormModel model, int userId);
    Task<bool> RemoveAsync(int id);
}