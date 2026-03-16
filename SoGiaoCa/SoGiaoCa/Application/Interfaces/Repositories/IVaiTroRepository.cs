using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories
{
    public interface IVaiTroRepository
    {
        Task<List<VaiTro>> GetAllActiveAsync();
        Task<VaiTro?> GetByIdAsync(int id);
        Task AddAsync(VaiTro entity);
        Task UpdateAsync(VaiTro entity);
        Task SoftDeleteAsync(int id, int userId);
    }
}
