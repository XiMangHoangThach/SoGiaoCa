using SoGiaoCa.Application.DTOs.CapQuanLy;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

public class CapQuanLyService : ICapQuanLyService
{
    private readonly ICapQuanLyRepository _repository;

    public CapQuanLyService(ICapQuanLyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<CapQuanLyViewModel>> GetActiveAsync()
    {
        var entities = await _repository.GetAllActiveAsync();
        return entities.Select(x => new CapQuanLyViewModel
        {
            Id = x.Id,
            TenCapQuanLy = x.TenCapQuanLy,
            GiaTriCap = x.GiaTriCap,
            Description = x.Description,
            IsActive = x.IsActive,
            CreatedDate = x.CreatedDate
        }).ToList();
    }

    public async Task<CapQuanLyFormModel?> GetByIdForEditAsync(int id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;
        return new CapQuanLyFormModel
        {
            Id = x.Id,
            TenCapQuanLy = x.TenCapQuanLy,
            GiaTriCap = x.GiaTriCap,
            Description = x.Description,
            IsActive = x.IsActive
        };
    }

    public async Task SaveAsync(CapQuanLyFormModel model)
    {
        if (model.Id == 0)
        {
            var entity = new CapQuanLy
            {
                TenCapQuanLy = model.TenCapQuanLy,
                GiaTriCap = model.GiaTriCap,
                Description = model.Description,
                IsActive = model.IsActive ?? true,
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
                entity.TenCapQuanLy = model.TenCapQuanLy;
                entity.GiaTriCap = model.GiaTriCap;
                entity.Description = model.Description;
                entity.IsActive = model.IsActive ?? true;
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