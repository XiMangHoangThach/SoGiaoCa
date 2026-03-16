using AutoMapper;
using SoGiaoCa.Application.DTOs.ViTriCongTac_NhaAnCa;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application;
public class ViTriCongTacNhaAnCaAppService : IViTriCongTacNhaAnCaAppService
{
    private readonly IViTriCongTacNhaAnCaRepository _repo;
    private readonly IMapper _mapper;

    public ViTriCongTacNhaAnCaAppService(IViTriCongTacNhaAnCaRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<List<ViTriCongTacNhaAnCaViewModel>> GetListAsync()
    {
        var entities = await _repo.GetAllWithIncludeAsync();
        return entities.Select(e => new ViTriCongTacNhaAnCaViewModel
        {
            Id = e.Id,
            ViTriCongTacId = e.ViTriCongTacId,
            TenViTri = e.ViTriCongTac?.TenViTri ?? "N/A",
            NhaAnCaId = e.NhaAnCaId,
            TenNhaAn = e.NhaAnCa?.Ten ?? "N/A",
            LoaiHinh = (byte)(e.Status) // Giả định dùng Status hoặc thêm trường LoaiHinh vào Entity
        }).ToList();
    }

    public async Task<ViTriCongTacNhaAnCaFormModel> GetForEditAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return _mapper.Map<ViTriCongTacNhaAnCaFormModel>(entity);
    }

    public async Task<bool> SaveAsync(ViTriCongTacNhaAnCaFormModel model, int userId)
    {
        if (model.Id == 0)
        {
            var entity = _mapper.Map<ViTriCongTacNhaAnCa>(model);
            entity.CreatedBy = userId;
            entity.Status = model.LoaiHinh; // Lưu loại hình vào Status hoặc trường tương ứng
            await _repo.AddAsync(entity);
        }
        else
        {
            var entity = await _repo.GetByIdAsync(model.Id);
            if (entity == null) return false;
            _mapper.Map(model, entity);
            entity.ModifiedBy = userId;
            entity.Status = model.LoaiHinh;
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