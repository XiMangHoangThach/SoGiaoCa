using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.LichTrucMacDinh;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

using SoGiaoCa.Infrastructure.Data;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Services.Application;

public class LichTrucMacDinhService : ILichTrucMacDinhService
{
    private readonly ILichTrucMacDinhRepository _repository;
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;
    private readonly IMasterDataCache _masterCache;
    private readonly IViTriCongTacRepository _viTriRepository;

    public LichTrucMacDinhService(
        ILichTrucMacDinhRepository repository,
        IDbContextFactory<SGCDbContext> contextFactory,
        IMasterDataCache masterCache,
        IViTriCongTacRepository viTriRepository)
    {
        _repository = repository;
        _contextFactory = contextFactory;
        _masterCache = masterCache;
        _viTriRepository = viTriRepository;
    }

    public async Task<IEnumerable<LichTrucMacDinhViewModel>> GetListAsync()
    {
        var entities = await _repository.GetAllWithDetailsAsync();
        return entities.Select(MapToViewModel).ToList();
    }

    /// <summary>
    /// Truy vấn lịch trực đã lưu từ Database theo dải ngày
    /// </summary>
    public async Task<List<LichTrucMacDinhViewModel>> GetSavedLichByDateAsync(DateTime startDate, DateTime endDate, int? viTriId = null, int? kipId = null)
    {
        var entities = await _repository.GetByDateRangeAsync(startDate, endDate, viTriId, kipId);
        return entities.Select(MapToViewModel).ToList();
    }

    public async Task<LichTrucMacDinhFormModel?> GetByIdForEditAsync(int id)
    {
        var x = await _repository.GetByIdAsync(id);
        if (x == null) return null;

        return new LichTrucMacDinhFormModel
        {
            Id = x.Id,
            NgayApDung = x.NgayApDung,
            MaCaId = x.MaCaId,
            NhanSuId = x.NhanSuId,
            ViTriCongTacId = x.ViTriCongTacId,
            KipTrucId = x.KipTrucId,
            MaKipTruc = x.MaKipTruc,
            Description = x.Description
        };
    }

    public async Task<List<LichTrucMacDinhViewModel>> GetCalculatedPreviewAsync(int viTriId, int kipId, DateTime targetDate)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var listCas = await context.CauHinhCas.Where(x => x.IsActive).ToListAsync();

        var assignments = await context.PersonViTriCongTacKipTrucVaiTros
            .Include(x => x.KipTruc)
                .ThenInclude(k => k.QuyTacXoayCa)
                    .ThenInclude(q => q.BuocXoayCas)
            .Where(x => x.ViTriCongTacId == viTriId && x.KipTrucId == kipId && x.IsActive)
            .ToListAsync();

        var previewList = new List<LichTrucMacDinhViewModel>();

        foreach (var item in assignments)
        {
            if (item.KipTruc?.QuyTacXoayCa == null) continue;

            var personCache = _masterCache.GetPersonFromCache(item.PersonId);
            var (caId, _) = CalculateShiftInternal(item.KipTruc, targetDate);

            if (caId.HasValue)
            {
                var caInfo = listCas.FirstOrDefault(c => c.Id == caId.Value);
                previewList.Add(new LichTrucMacDinhViewModel
                {
                    NhanSuId = item.PersonId,
                    TenNhanSu = personCache?.FullName ?? $"ID: {item.PersonId}",
                    TenDonVi = personCache?.OrganizationName ?? "N/A",
                    OrganizationId = personCache?.OrganizationId ?? 0,
                    MaCaId = caId,
                    TenCa = caInfo?.TenCa ?? $"Ca {caId}",
                    ViTriCongTacId = viTriId,
                    NgayApDung = targetDate.Date
                });
            }
        }

        return previewList.OrderBy(x => x.TenNhanSu).ToList();
    }

    public async Task SaveAsync(LichTrucMacDinhFormModel model)
    {
        if (model.Id == 0) // THIẾT LẬP HÀNG LOẠT
        {
            // 1. Dọn dẹp dữ liệu cũ trong khoảng thời gian đã chọn
            await _repository.DeleteRangeAsync(
                model.ViTriCongTacId ?? 0,
                model.KipTrucId ?? 0,
                model.NgayApDung ?? DateTime.Today,
                model.DenNgay ?? DateTime.Today);

            using var context = await _contextFactory.CreateDbContextAsync();

            // 2. Lấy danh sách nhân sự được phân quyền tại vị trí/kíp này
            var assignments = await context.PersonViTriCongTacKipTrucVaiTros
                .Include(x => x.KipTruc)
                    .ThenInclude(k => k.QuyTacXoayCa)
                        .ThenInclude(q => q.BuocXoayCas)
                .Where(x => x.ViTriCongTacId == model.ViTriCongTacId
                         && x.KipTrucId == model.KipTrucId
                         && x.IsActive)
                .ToListAsync();

            var newList = new List<LichTrucMacDinh>();
            DateTime startDate = (model.NgayApDung ?? DateTime.Today).Date;
            DateTime endDate = (model.DenNgay ?? startDate).Date;

            // 3. Quét từng ngày để tính toán ca làm việc
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                foreach (var item in assignments)
                {
                    if (item.KipTruc == null) continue;

                    var (caId, _) = CalculateShiftInternal(item.KipTruc, date);

                    if (caId.HasValue)
                    {
                        newList.Add(new LichTrucMacDinh
                        {
                            NgayApDung = date,
                            MaCaId = caId.Value,
                            NhanSuId = item.PersonId,
                            ViTriCongTacId = model.ViTriCongTacId ?? 0,
                            KipTrucId = model.KipTrucId ?? 0,
                            MaKipTruc = model.MaKipTruc,
                            SessionId = model.SessionId,
                            CreatedBy = model.UserId,
                            ModifiedBy = model.UserId,
                            CreatedDate = DateTime.Now,
                            ModifiedDate = DateTime.Now,
                            Status = 1,
                            IsActive = true
                        });
                    }
                }
            }

            if (newList.Any()) await _repository.AddRangeAsync(newList);
        }
        else // SỬA ĐƠN LẺ
        {
            await _repository.UpdateSingleAsync(
                model.Id,
                model.MaCaId ?? 0,
                model.Description ?? "",
                model.UserId);
        }
    }

    public async Task SoftDeleteAsync(int id, int userId)
    {
        await _repository.SoftDeleteAsync(id, userId);
    }

    public async Task<List<LookupDto>> GetViTriLookupAsync()
    {
        var list = await _viTriRepository.GetAllActiveAsync();
        return list.Select(x => new LookupDto { Id = x.Id, Ten = x.TenViTri }).ToList();
    }

    public async Task<List<LichTrucMacDinhViewModel>> GetLichTrucTheoCaVaNgayAsync(DateTime ngay, int caId, int? donViId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();

        var query = context.LichTrucMacDinhs
            .Include(x => x.ViTriCongTac)
            .Include(x => x.CauHinhCa)
            .Where(x => x.NgayApDung.Date == ngay.Date && x.MaCaId == caId && x.IsActive && x.Status != 20);

        var entities = await query.ToListAsync();

        return entities.Select(MapToViewModel)
                      // .Where(x => !donViId.HasValue || x.OrganizationId == donViId)
                       .ToList();
    }

    // --- HELPER METHODS ---

    private LichTrucMacDinhViewModel MapToViewModel(LichTrucMacDinh x)
    {
        var p = _masterCache.GetPersonFromCache(x.NhanSuId);
        return new LichTrucMacDinhViewModel
        {
            Id = x.Id,
            NgayApDung = x.NgayApDung,
            MaCaId = x.MaCaId,
            TenCa = x.CauHinhCa?.TenCa ?? $"Ca {x.MaCaId}",
            NhanSuId = x.NhanSuId,
            TenNhanSu = p?.FullName ?? $"ID: {x.NhanSuId}",
            TenDonVi = p?.OrganizationName ?? "N/A",
            OrganizationId = p?.OrganizationId ?? 0, // Đã sửa từ O sang OrganizationId
            ViTriCongTacId = x.ViTriCongTacId,
            TenViTri = x.ViTriCongTac?.TenViTri ?? "N/A",
            MaKipTruc = x.MaKipTruc,
            KipTrucId = x.KipTrucId,
            IsActive = x.IsActive,
            Description = x.Description ?? ""
        };
    }

    private (int? CaId, string TenCa) CalculateShiftInternal(KipTruc kip, DateTime targetDate)
    {
        var quyTac = kip?.QuyTacXoayCa;
        if (quyTac == null || quyTac.BuocXoayCas == null || !quyTac.BuocXoayCas.Any())
            return (null, "Chưa cấu hình");

        // Tổng số ngày trong 1 chu kỳ (VD: 8 ngày)
        int cycleLength = quyTac.BuocXoayCas.Sum(x => x.SoNgayThucHien);
        if (cycleLength == 0) return (null, "Lỗi cấu hình bước");

        // Tính Modulo chuẩn cho cả ngày trong quá khứ
        int diffDays = (targetDate.Date - kip.NgayBatDauChuKy.Date).Days;
        int dayInCycle = ((diffDays % cycleLength) + cycleLength) % cycleLength;

        int accumulatedDays = 0;
        // Duyệt theo thứ tự để xác định điểm rơi trong chu kỳ
        foreach (var buoc in quyTac.BuocXoayCas.OrderBy(x => x.ThuTu))
        {
            accumulatedDays += buoc.SoNgayThucHien;
            if (dayInCycle < accumulatedDays)
            {
                if (buoc.IsNgayNghi || !buoc.MaCaId.HasValue)
                    return (null, "Nghỉ");

                return (buoc.MaCaId, "Đi làm");
            }
        }
        return (null, "Nghỉ");
    }
}