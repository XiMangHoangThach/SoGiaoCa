using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface IQuyTacXoayCaRepository
{
    // ⭐️ Đảm bảo tên hàm là GetAllActiveAsync
    Task<List<QuyTacXoayCa>> GetAllActiveAsync();

    Task<QuyTacXoayCa?> GetByIdWithDetailsAsync(int id);
    Task AddAsync(QuyTacXoayCa entity);
    Task UpdateAsync(QuyTacXoayCa entity);
    Task SoftDeleteAsync(int id, int userId);
}