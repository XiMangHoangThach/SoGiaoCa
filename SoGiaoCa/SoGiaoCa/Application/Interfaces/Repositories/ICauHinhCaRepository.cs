using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories
{
    public interface ICauHinhCaRepository
    {
        Task<List<CauHinhCa>> GetAllActiveAsync();
        Task<CauHinhCa?> GetByIdAsync(int id);
        Task<CauHinhCa> AddAsync(CauHinhCa entity);
        Task<CauHinhCa> UpdateAsync(CauHinhCa entity);
        Task<bool> IsMaCaUniqueAsync(string maCa, int id = 0);
        Task<int> SaveChangesAsync();
    }
}
