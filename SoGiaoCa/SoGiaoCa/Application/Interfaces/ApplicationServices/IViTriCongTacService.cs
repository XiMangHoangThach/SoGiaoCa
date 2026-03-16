using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.ViTriCongTac;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface IViTriCongTacService
    {
        /// <summary>
        /// Lấy danh sách vị trí công tác đang hoạt động (kèm tên Tổ chức từ Cache)
        /// </summary>
        Task<List<ViTriCongTacViewModel>> GetActiveAsync();

        /// <summary>
        /// Lấy thông tin chi tiết một vị trí công tác theo ID
        /// </summary>
        Task<ViTriCongTacViewModel?> GetByIdAsync(int id);

        /// <summary>
        /// Lưu (Thêm mới hoặc Cập nhật) vị trí công tác
        /// </summary>
        /// <param name="model">Dữ liệu từ Form</param>
        /// <returns>ID của bản ghi đã lưu</returns>
        Task<int> SaveAsync(ViTriCongTacFormModel model);

        /// <summary>
        /// Xóa mềm vị trí công tác (Chuyển Status sang 20)
        /// </summary>
        /// <param name="id">ID vị trí</param>
        /// <param name="UserId">ID người thực hiện</param>
        /// <param name="softDeleteStatusCode">Mã trạng thái xóa (mặc định 20)</param>
        Task SoftDeleteAsync(int id, int? UserId, int softDeleteStatusCode = 20);

        /// <summary>
        /// Lấy danh sách rút gọn phục vụ các ô chọn (Dropdown/Select)
        /// </summary>
        Task<List<LookupDto>> GetLookupAsync();
    }
}