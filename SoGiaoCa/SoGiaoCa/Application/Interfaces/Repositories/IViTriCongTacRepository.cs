using SoGiaoCa.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Repositories
{
    public interface IViTriCongTacRepository
    {
        // Lấy danh sách các vị trí chưa bị xóa (Status != 20)
        Task<List<ViTriCongTac>> GetAllActiveAsync();

        // Lấy thông tin chi tiết một vị trí
        Task<ViTriCongTac?> GetByIdAsync(int id);

        // Thêm mới và lưu ngay vào DB
        Task<ViTriCongTac> AddAsync(ViTriCongTac entity);

        // Cập nhật và lưu ngay vào DB
        Task<ViTriCongTac> UpdateAsync(ViTriCongTac entity);

        // Xóa mềm (chuyển Status = 20 và IsActive = false) và lưu ngay
        Task SoftDeleteAsync(int id, int userId);

        // Kiểm tra trùng tên vị trí (phục vụ Validation)
        Task<bool> IsTenViTriUniqueAsync(string tenViTri, int id = 0);
    }
}