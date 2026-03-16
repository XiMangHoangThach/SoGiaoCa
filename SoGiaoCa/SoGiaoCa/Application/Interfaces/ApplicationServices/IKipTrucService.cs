
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.KipTruc;
namespace SoGiaoCa.Application.Interfaces.ApplicationServices;


public interface IKipTrucService
{
    Task<List<KipTrucViewModel>> GetAllAsync();
    Task<KipTrucFormModel?> GetByIdForEditAsync(int id);
    Task<bool> SaveAsync(KipTrucFormModel model, int userId);
    Task<bool> DeleteAsync(int id, int userId);
    Task<List<LookupDto>> GetLookupAsync();
}