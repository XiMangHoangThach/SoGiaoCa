using SoGiaoCa.Domain.Entities;


namespace SoGiaoCa.Application.Interfaces.Repositories
{
    public interface ILoaiCongRepository : IGenericRepository<LoaiCong>
    {
        Task<List<LoaiCong>> GetAllActiveAsync();
    }
}
