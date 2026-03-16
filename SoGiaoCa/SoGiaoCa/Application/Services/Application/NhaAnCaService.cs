namespace SoGiaoCa.Application.Services.Application;

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.NhaAnCa;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
public class NhaAnCaService : INhaAnCaService
{
    private readonly INhaAnCaRepository _repo;
    private readonly IMapper _mapper;

    public NhaAnCaService(INhaAnCaRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<NhaAnCaViewModel>> GetListAsync()
    {
        var entities = await _repo.GetAllAsync();
        return _mapper.Map<List<NhaAnCaViewModel>>(entities);
    }

    public async Task<NhaAnCaFormModel> GetForEditAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return _mapper.Map<NhaAnCaFormModel>(entity);
    }

    public async Task<bool> SaveAsync(NhaAnCaFormModel model, int userId)
    {
        if (model.Id == 0)
        {
            var entity = _mapper.Map<NhaAnCa>(model);
            entity.CreatedBy = userId;
            entity.SessionId = Guid.NewGuid();
            await _repo.AddAsync(entity);
        }
        else
        {
            var entity = await _repo.GetByIdAsync(model.Id);
            if (entity == null) return false;

            _mapper.Map(model, entity);
            entity.ModifiedBy = userId;
            entity.UpdateTimestamp();
            _repo.Update(entity);
        }
        return await _repo.SaveChangesAsync();
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return false;
        _repo.Delete(entity);
        return await _repo.SaveChangesAsync();
    }
}