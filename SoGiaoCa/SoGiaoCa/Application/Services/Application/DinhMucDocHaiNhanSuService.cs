using SoGiaoCa.Application.DTOs.DinhMucDocHaiNhaSu;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application;

public class DinhMucDocHaiNhanSuService : IDinhMucDocHaiNhanSuService
{
    private readonly IDinhMucDocHaiNhanSuRepository _repo;
    public DinhMucDocHaiNhanSuService(IDinhMucDocHaiNhanSuRepository repo) => _repo = repo;

    public async Task<List<DinhMucDocHaiNhanSuDto>> GetListAsync(CancellationToken ct)
    {
        var entities = await _repo.GetAllAsync(ct);
        return entities.Select(x => new DinhMucDocHaiNhanSuDto
        {
            Id = x.Id,
            CaNhanId = x.CaNhanId,
           
            MucHuongDocHai = x.MucHuongDocHai,
            DonGia = x.DonGia,
            Description = x.Description
        }).ToList();
    }

    public async Task<bool> SaveAsync(DinhMucDocHaiNhanSuDto dto, int userId, CancellationToken ct)
    {
        var entity = dto.Id > 0 ? await _repo.GetByIdAsync(dto.Id, ct) : new DinhMucDocHaiNhanSu();
        entity.CaNhanId = dto.CaNhanId;
        entity.MucHuongDocHai = dto.MucHuongDocHai;
        entity.DonGia = dto.DonGia;
        entity.Description = dto.Description;
        entity.ModifiedBy = userId;
        entity.ModifiedDate = DateTime.Now;

        if (entity.Id == 0)
        {
            entity.CreatedBy = userId;
            entity.CreatedDate = DateTime.Now;
            entity.IsActive = true;
        }
        return await _repo.UpsertAsync(entity, ct);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct) => _repo.DeleteAsync(id, ct);
}
