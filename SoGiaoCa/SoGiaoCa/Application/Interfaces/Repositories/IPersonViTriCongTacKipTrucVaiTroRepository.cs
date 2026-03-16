using SoGiaoCa.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Repositories;


public interface IPersonViTriCongTacKipTrucVaiTroRepository
{
    Task<IEnumerable<PersonViTriCongTacKipTrucVaiTro>> GetAllWithDetailsAsync();
    Task<PersonViTriCongTacKipTrucVaiTro?> GetByIdAsync(int id);
    Task AddAsync(PersonViTriCongTacKipTrucVaiTro entity);
    Task UpdateAsync(PersonViTriCongTacKipTrucVaiTro entity);
    Task SoftDeleteAsync(int id, int? modifiedByUserId);
}
