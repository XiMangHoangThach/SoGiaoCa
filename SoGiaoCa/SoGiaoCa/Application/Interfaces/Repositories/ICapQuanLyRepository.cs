using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Interfaces.Repositories;
public interface ICapQuanLyRepository
{
    Task<List<CapQuanLy>> GetAllActiveAsync();
    Task<CapQuanLy?> GetByIdAsync(int id);
    Task AddAsync(CapQuanLy entity);
    Task UpdateAsync(CapQuanLy entity);
    Task SoftDeleteAsync(int id, int userId);
}