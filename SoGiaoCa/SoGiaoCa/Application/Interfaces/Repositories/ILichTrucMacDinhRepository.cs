using SoGiaoCa.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Repositories;


using System.Collections.Generic;
using System.Threading.Tasks;


/// <summary>
/// Interface quản lý lưu trữ cho Lịch trực mặc định
/// </summary>
public interface ILichTrucMacDinhRepository
{
    // ----------------------------------------------------
    // PHƯƠNG THỨC ĐỌC (READ)
    // ----------------------------------------------------

    /// <summary>
    /// Lấy tất cả lịch trực mặc định đang hoạt động
    /// </summary>
    Task<IEnumerable<LichTrucMacDinh>> GetAllWithDetailsAsync();

    /// <summary>
    /// ⭐️ PHƯƠNG THỨC MỚI: Tìm kiếm lịch trực theo dải ngày
    /// Giúp người dùng xem lại lịch đã tạo trong một khoảng thời gian cụ thể
    /// </summary>
    Task<IEnumerable<LichTrucMacDinh>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? viTriId = null, int? kipId = null);

    /// <summary>
    /// Lấy thông tin chi tiết một bản ghi theo Id
    /// </summary>
    Task<LichTrucMacDinh?> GetByIdAsync(int id);


    // ----------------------------------------------------
    // PHƯƠNG THỨC GHI (WRITE)
    // ----------------------------------------------------

    /// <summary>
    /// Thêm mới một bản ghi lịch trực
    /// </summary>
    Task AddAsync(LichTrucMacDinh entity);

    /// <summary>
    /// Thêm hàng loạt bản ghi (Dùng cho thiết lập dải ngày)
    /// </summary>
    Task AddRangeAsync(IEnumerable<LichTrucMacDinh> entities);

    /// <summary>
    /// Cập nhật thông tin bản ghi
    /// </summary>
    Task UpdateAsync(LichTrucMacDinh entity);

    /// <summary>
    /// Cập nhật nhanh một bản ghi đơn lẻ
    /// </summary>
    Task UpdateSingleAsync(int id, int maCaId, string? description, int userId);


    // ----------------------------------------------------
    // PHƯƠNG THỨC XÓA (DELETE)
    // ----------------------------------------------------

    /// <summary>
    /// Xóa các bản ghi cũ trong một dải ngày của một Kíp tại một Vị trí
    /// </summary>
    Task DeleteRangeAsync(int viTriId, int kipId, DateTime start, DateTime end);

    /// <summary>
    /// Xóa mềm một bản ghi (Status = 20)
    /// </summary>
    Task SoftDeleteAsync(int id, int userId);

    /// <summary>
    /// Xóa vật lý (Dùng cho các trường hợp dọn dẹp hệ thống)
    /// </summary>
    Task DeleteAsync(int id);
}