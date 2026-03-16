using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;

public interface INhaAnCaRepository
{
    Task<List<NhaAnCa>> GetAllAsync();
    Task<NhaAnCa?> GetByIdAsync(int id);
    Task AddAsync(NhaAnCa entity);
    void Update(NhaAnCa entity);
    void Delete(NhaAnCa entity);
    Task<bool> SaveChangesAsync();
}
