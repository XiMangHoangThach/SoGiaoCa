namespace SoGiaoCa.Application.Interfaces.Repositories;

using SoGiaoCa.Domain.Entities;
public interface IViTriCongTacNhaAnCaRepository
{
    Task<List<ViTriCongTacNhaAnCa>> GetAllWithIncludeAsync();
    Task<ViTriCongTacNhaAnCa?> GetByIdAsync(int id);
    Task AddAsync(ViTriCongTacNhaAnCa entity);
    void Update(ViTriCongTacNhaAnCa entity);
    void Delete(ViTriCongTacNhaAnCa entity);
    Task<bool> SaveChangesAsync();
}