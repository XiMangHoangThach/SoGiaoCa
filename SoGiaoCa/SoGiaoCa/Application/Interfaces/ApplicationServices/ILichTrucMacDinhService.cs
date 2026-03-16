using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Common; // Nếu bạn cần dùng LookupDto cho các dropdown
using SoGiaoCa.Application.DTOs.LichTrucMacDinh;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;




public interface ILichTrucMacDinhService
{
    /// <summary>
    /// Lấy danh sách lịch trực mặc định đã được làm giàu thông tin nhân sự từ Cache
    /// </summary>
    Task<IEnumerable<LichTrucMacDinhViewModel>> GetListAsync();

    /// <summary>
    /// ⭐️ PHƯƠNG THỨC MỚI: Tìm kiếm lịch trực đã lưu theo dải ngày
    /// Dùng để hiển thị lại lịch đã tạo trên UI cho người dùng xem/kiểm tra.
    /// </summary>
    Task<List<LichTrucMacDinhViewModel>> GetSavedLichByDateAsync(DateTime startDate, DateTime endDate, int? viTriId = null, int? kipId = null);

    /// <summary>
    /// Lấy dữ liệu một bản ghi cụ thể để phục vụ việc sửa đổi đơn lẻ
    /// </summary>
    Task<LichTrucMacDinhFormModel?> GetByIdForEditAsync(int id);

    /// <summary>
    /// Tính toán xem vào một ngày cụ thể, nhân sự thuộc kíp/vị trí đó làm ca nào
    /// Dùng để hiển thị bảng Preview (xem trước) TRƯỚC KHI BẤM LƯU
    /// </summary>
    Task<List<LichTrucMacDinhViewModel>> GetCalculatedPreviewAsync(int viTriId, int kipId, DateTime targetDate);

    /// <summary>
    /// Lưu dữ liệu lịch trực
    /// - Nếu Id = 0: Thực hiện tính toán và gán lịch hàng loạt theo dải ngày
    /// - Nếu Id > 0: Thực hiện điều chỉnh đơn lẻ cho một bản ghi
    /// </summary>
    Task SaveAsync(LichTrucMacDinhFormModel model);

    /// <summary>
    /// Xóa mềm bản ghi (Chuyển trạng thái Status = 20)
    /// </summary>
    Task SoftDeleteAsync(int id, int userId);

    /// <summary>
    /// Lấy danh sách vị trí công tác (local db) để nạp vào dropdown
    /// </summary>
    Task<List<LookupDto>> GetViTriLookupAsync();

    /// <summary>
    /// Lấy lịch trực phục vụ việc điểm danh hoặc báo cáo theo ca cụ thể
    /// </summary>
    Task<List<LichTrucMacDinhViewModel>> GetLichTrucTheoCaVaNgayAsync(DateTime ngay, int caId, int? donViId);
}