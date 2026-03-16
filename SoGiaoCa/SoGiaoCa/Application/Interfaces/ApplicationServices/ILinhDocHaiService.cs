using SoGiaoCa.Application.DTOs.DangKyDocHai;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.ApplicationServices;


public interface ILinhDocHaiService
{
    /// <summary>
    /// Lấy dữ liệu khởi tạo cho bảng kê đăng ký độc hại dựa trên vị trí công tác và thời gian.
    /// Logic sẽ lọc những nhân sự thuộc vị trí và chưa đăng ký ở nơi khác trong cùng kỳ.
    /// </summary>
    /// <param name="viTriId">ID của Vị trí công tác (DonViId)</param>
    /// <param name="thang">Tháng tính độc hại</param>
    /// <param name="nam">Năm tính độc hại</param>
    /// <param name="ct">CancellationToken để hủy tác vụ khi cần</param>
    /// <returns>Đối tượng DTO chứa toàn bộ ma trận nhân sự và vật tư</returns>
    Task<DangKyLinhDocHaiDto> GetFormDangKyAsync(int viTriId, int thang, int nam, CancellationToken ct = default);

    /// <summary>
    /// Lưu dữ liệu đăng ký độc hại tập trung cho cả nhóm.
    /// Bao gồm việc tạo bản ghi bảng LinhDocHai và các bản ghi ChiTietLinhDocHai tương ứng.
    /// </summary>
    /// <param name="data">Dữ liệu ma trận đã nhập từ giao diện</param>
    /// <param name="userId">ID người thực hiện (int - lấy từ SgcManagerBase)</param>
    /// <param name="gid">Mã phiên làm việc (string - lấy từ Gid của MasterCache)</param>
    /// <param name="ct">CancellationToken</param>
    /// <returns>Kết quả thực hiện và thông báo lỗi nếu có</returns>
    Task<DataReturn> SaveDangKyAsync(DangKyLinhDocHaiDto data, int userId, string gid, CancellationToken ct = default);
}
