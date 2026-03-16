using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.CongViecChuanHoa;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Application;


public class CongViecChuanHoaService : ICongViecChuanHoaService
{
    private readonly ICongViecChuanHoaRepository _repo;
    private readonly IDbContextFactory<SGCDbContext> _contextFactory; // Để lấy danh mục Vị trí nhanh

    public CongViecChuanHoaService(ICongViecChuanHoaRepository repo, IDbContextFactory<SGCDbContext> contextFactory)
    {
        _repo = repo;
        _contextFactory = contextFactory;
    }

    // Pass-through calls
    public async Task<List<CongViecChuanHoaViewModel>> GetAllAsync() => await _repo.GetViewModelsAsync();
    public async Task<CongViecChuanHoaFormModel> GetByIdAsync(int id) => await _repo.GetFormModelAsync(id);
    public async Task<List<WorkStatisticDto>> GetSuggestionsAsync(string search) => await _repo.GetStatisticsAsync(search);
    public async Task<bool> SaveAsync(CongViecChuanHoaFormModel model, int userId) => await _repo.SaveAsync(model, userId);
    public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);

    public async Task<List<ViTriCongTac>> GetViTriCongTacsAsync()
    {
        using var context = _contextFactory.CreateDbContext();
        return await context.ViTriCongTacs.Where(x => x.IsActive).ToListAsync();
    }

    public async Task<List<CongViecChuanHoaViTriCongTac>> GetByViTriAsync(int viTriId)
    {
        using var context = _contextFactory.CreateDbContext();
        // Lấy danh sách công việc chuẩn hóa được gán cho vị trí này và được đánh dấu là mặc định giao việc
        return await context.CongViecChuanHoaViTriCongTacs
            .Where(x => x.ViTriCongTacId == viTriId && x.IsMacDinhGiaoViec)
            .OrderBy(x => x.STT)
            .ToListAsync();
    }
}