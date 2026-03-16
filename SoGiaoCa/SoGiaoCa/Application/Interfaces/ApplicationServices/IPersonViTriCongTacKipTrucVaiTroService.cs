using SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Services;

public interface IPersonViTriCongTacKipTrucVaiTroService
{
    // =====================================================
    // PHƯƠNG THỨC ĐỌC (READ)
    // =====================================================

    /// <summary>
    /// Lấy tất cả danh sách phân quyền đang hoạt động.
    /// Logic thực hiện gộp dữ liệu từ SQL nội bộ (ViTri, VaiTro, KipTruc) 
    /// với IMasterDataCache để lấy thông tin nhân sự (TenNhanVien, TenDonVi).
    /// </summary>
    Task<List<PersonViTriCongTacKipTrucVaiTroViewModel>> GetAllAsync();

    /// <summary>
    /// Lấy thông tin chi tiết của một bản ghi theo Id để nạp vào Form chỉnh sửa.
    /// Trả về FormModel chứa đầy đủ thông tin để bind lên UI.
    /// </summary>
    /// <param name="id">Id của bản ghi phân quyền</param>
    Task<PersonViTriCongTacKipTrucVaiTroFormModel?> GetByIdForEditAsync(int id);


    // =====================================================
    // PHƯƠNG THỨC GHI (WRITE)
    // =====================================================

    /// <summary>
    /// Lưu dữ liệu phân quyền (Thêm mới nếu Id = 0, cập nhật nếu Id > 0).
    /// Phương thức này chịu trách nhiệm:
    /// 1. Ánh xạ dữ liệu từ FormModel sang Entity.
    /// 2. Gán thông tin Audit (CreatedBy, ModifiedBy, SessionId).
    /// 3. Xử lý logic nghiệp vụ trước khi gọi Repository để lưu.
    /// </summary>
    /// <param name="model">Dữ liệu từ Form</param>
    Task SaveAsync(PersonViTriCongTacKipTrucVaiTroFormModel model);


    // =====================================================
    // PHƯƠNG THỨC XÓA (DELETE)
    // =====================================================

    /// <summary>
    /// Xóa mềm bản ghi khỏi hệ thống bằng cách cập nhật trạng thái IsActive = false và Status = 20.
    /// </summary>
    /// <param name="id">Id bản ghi cần xóa</param>
    /// <param name="userId">Id người thực hiện xóa để ghi log ModifiedBy</param>
    Task SoftDeleteAsync(int id, int? userId);
}