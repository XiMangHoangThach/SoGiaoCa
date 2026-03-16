namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

using SoGiaoCa.Application.DTOs.NhaAnCa;

public interface INhaAnCaService
{
    Task<List<NhaAnCaViewModel>> GetListAsync();
    Task<NhaAnCaFormModel> GetForEditAsync(int id);
    Task<bool> SaveAsync(NhaAnCaFormModel model, int userId);
    Task<bool> RemoveAsync(int id);
}