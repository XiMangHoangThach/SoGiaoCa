
namespace SoGiaoCa.Application.Interfaces.Repositories;

using global::SoGiaoCa.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IKipTrucRepository
{
    /// <summary>
    /// Lấy toàn bộ danh sách kíp trực (chỉ các trường cơ bản)
    /// </summary>
    Task<List<KipTruc>> GetAllAsync();

    /// <summary>
    /// Lấy danh sách kíp trực kèm theo thông tin Quy tắc xoay ca (để hiển thị tên quy tắc)
    /// </summary>
    Task<List<KipTruc>> GetAllWithDetailsAsync();

    /// <summary>
    /// Lấy thông tin chi tiết một kíp trực theo ID
    /// </summary>
    Task<KipTruc?> GetByIdAsync(int id);

    /// <summary>
    /// Thêm mới một kíp trực
    /// </summary>
    Task AddAsync(KipTruc entity);

    /// <summary>
    /// Cập nhật thông tin kíp trực
    /// </summary>
    void Update(KipTruc entity);

    /// <summary>
    /// Xóa logic kíp trực (thay đổi trạng thái IsActive)
    /// </summary>
    Task DeleteAsync(int id);

    /// <summary>
    /// Lưu các thay đổi vào Database
    /// </summary>
    Task<int> SaveChangesAsync();
}