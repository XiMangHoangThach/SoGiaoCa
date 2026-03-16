using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.QuyTacXoayCa;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;

public interface IQuyTacXoayCaService
{
    
        // ⭐️ Đảm bảo tên hàm là GetAllAsync (hoặc GetAllActiveAsync tùy bạn chọn, nhưng phải khớp với Manager)
        Task<List<QuyTacXoayCaViewModel>> GetAllAsync();

        Task<QuyTacXoayCaFormModel?> GetByIdForEditAsync(int id);

        // ⭐️ Thêm sessionId vào tham số để đồng bộ logic Audit
        Task SaveAsync(QuyTacXoayCaFormModel model, int? userId, Guid sessionId);

        Task SoftDeleteAsync(int id, int? userId);

        Task<List<LookupDto>> GetLookupAsync();
    
}