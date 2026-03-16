using SoGiaoCa.Application.DTOs.VaiTro;
using SoGiaoCa.Application.DTOs.VaiTrol;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application;
public class VaiTroService : IVaiTroService
{
    private readonly IVaiTroRepository _repository;

    public VaiTroService(IVaiTroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VaiTroViewModel>> GetActiveAsync()
    {
        var entities = await _repository.GetAllActiveAsync();
        return entities.Select(x => new VaiTroViewModel
        {
            Id = x.Id,
            TenVaiTro = x.TenVaiTro,
            MaVaiTro = x.MaVaiTro,
            Description = x.Description,
            IsActive = x.IsActive,
            CreatedDate = x.CreatedDate
        }).ToList();
    }

    public async Task<VaiTroFormModel?> GetByIdForEditAsync(int id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new VaiTroFormModel
        {
            Id = x.Id,
            TenVaiTro = x.TenVaiTro,
            MaVaiTro = x.MaVaiTro,
            Description = x.Description,
            IsActive = x.IsActive
        };
    }

    public async Task SaveAsync(VaiTroFormModel model)
    {
        if (model.Id == 0)
        {
            var entity = new VaiTro
            {
                TenVaiTro = model.TenVaiTro,
                MaVaiTro = model.MaVaiTro,
                Description = model.Description,
                IsActive = model.IsActive,
                Status = 1,
                CreatedBy = model.UserId,
                CreatedDate = DateTime.Now,
                ModifiedBy = model.UserId,
                ModifiedDate = DateTime.Now,
                SessionId = model.SessionId
            };
            await _repository.AddAsync(entity);
        }
        else
        {
            var entity = await _repository.GetByIdAsync(model.Id);
            if (entity != null)
            {
                entity.TenVaiTro = model.TenVaiTro;
                entity.MaVaiTro = model.MaVaiTro;
                entity.Description = model.Description;
                entity.IsActive = model.IsActive;
                entity.ModifiedBy = model.UserId;
                entity.ModifiedDate = DateTime.Now;
                await _repository.UpdateAsync(entity);
            }
        }
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        await _repository.SoftDeleteAsync(id, userId);
    }
}