using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.QuyTacXoayCa;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using static MudBlazor.CategoryTypes;

namespace SoGiaoCa.Application.Services.Application;

public class QuyTacXoayCaService : IQuyTacXoayCaService
{
    private readonly IQuyTacXoayCaRepository _repository;
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public QuyTacXoayCaService(
        IQuyTacXoayCaRepository repository,
        IDbContextFactory<SGCDbContext> contextFactory)
    {
        _repository = repository;
        _contextFactory = contextFactory;
    }

    /// <summary>
    /// Lấy danh sách quy tắc hiển thị lên Grid (Manager)
    /// </summary>
    public async Task<List<QuyTacXoayCaViewModel>> GetAllAsync()
    {
        var entities = await _repository.GetAllActiveAsync();
        return entities.Select(x => new QuyTacXoayCaViewModel
        {
            Id = x.Id,
            MaQuyTac = x.MaQuyTac,
            TenQuyTac = x.TenQuyTac,
            SoNgayTrongChuKy = x.SoNgayTrongChuKy,
            IsActive = x.IsActive,
            Description = x.Description
        }).ToList();
    }

    /// <summary>
    /// Lấy chi tiết quy tắc và các bước để nạp vào Form chỉnh sửa
    /// </summary>
    public async Task<QuyTacXoayCaFormModel?> GetByIdForEditAsync(int id)
    {
        var entity = await _repository.GetByIdWithDetailsAsync(id);
        if (entity == null) return null;

        return new QuyTacXoayCaFormModel
        {
            Id = entity.Id,
            MaQuyTac = entity.MaQuyTac,
            TenQuyTac = entity.TenQuyTac,
            SoNgayTrongChuKy = entity.SoNgayTrongChuKy,
            Description = entity.Description,
            IsActive = entity.IsActive,
            // Map danh sách bước con
            BuocXoayCas = entity.BuocXoayCas
                .Where(b => b.Status != 20)
                .OrderBy(b => b.ThuTu)
                .Select(b => new BuocXoayCaFormModel
                {
                    Id = b.Id,
                    ThuTu = b.ThuTu,
                    SoNgayThucHien = b.SoNgayThucHien,
                    MaCaId = b.MaCaId,
                    IsNgayNghi = b.IsNgayNghi
                }).ToList()
        };
    }

    /// <summary>
    /// Lưu dữ liệu (Thêm mới hoặc Cập nhật)
    /// </summary>
    public async Task SaveAsync(QuyTacXoayCaFormModel model, int? userId, Guid sessionId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        int currentUserId = userId ?? 0;

        if (model.Id == 0)
        {
            // --- THÊM MỚI ---
            var entity = new QuyTacXoayCa
            {
                MaQuyTac = model.MaQuyTac,
                TenQuyTac = model.TenQuyTac,
                SoNgayTrongChuKy = model.SoNgayTrongChuKy,
                Description = model.Description,
                IsActive = model.IsActive,
                Status = 1,
                CreatedBy = currentUserId,
                ModifiedBy = currentUserId,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
                SessionId = sessionId,
                // Map danh sách bước con trực tiếp vào ICollection
                BuocXoayCas = model.BuocXoayCas.Select(b => new BuocXoayCa
                {
                    ThuTu = b.ThuTu,
                    SoNgayThucHien = b.SoNgayThucHien,
                    MaCaId = b.IsNgayNghi ? null : b.MaCaId, // Nếu nghỉ thì MaCaId = null
                    IsNgayNghi = b.IsNgayNghi,
                    Status = 1,
                    IsActive = true,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    SessionId = sessionId
                }).ToList()
            };
            context.QuyTacXoayCas.Add(entity);
        }
        else
        {
            // --- CẬP NHẬT ---
            var entity = await context.QuyTacXoayCas
                .Include(x => x.BuocXoayCas)
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (entity == null) throw new Exception("Không tìm thấy dữ liệu để cập nhật.");

            // Cập nhật thông tin Master
            entity.MaQuyTac = model.MaQuyTac;
            entity.TenQuyTac = model.TenQuyTac;
            entity.SoNgayTrongChuKy = model.SoNgayTrongChuKy;
            entity.Description = model.Description;
            entity.IsActive = model.IsActive;
            entity.ModifiedBy = currentUserId;
            entity.ModifiedDate = DateTime.Now;

            // Xử lý Detail: Xóa toàn bộ các bước cũ và thêm lại từ Form để đảm bảo tính đúng đắn của chu kỳ
            context.BuocXoayCas.RemoveRange(entity.BuocXoayCas);

            foreach (var b in model.BuocXoayCas)
            {
                entity.BuocXoayCas.Add(new BuocXoayCa
                {
                    ThuTu = b.ThuTu,
                    SoNgayThucHien = b.SoNgayThucHien,
                    MaCaId = b.IsNgayNghi ? null : b.MaCaId,
                    IsNgayNghi = b.IsNgayNghi,
                    Status = 1,
                    IsActive = true,
                    CreatedBy = currentUserId,
                    ModifiedBy = currentUserId,
                    CreatedDate = DateTime.Now,
                    ModifiedDate = DateTime.Now,
                    SessionId = sessionId
                });
            }
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Xóa mềm quy tắc (Status = 20)
    /// </summary>
    public async Task SoftDeleteAsync(int id, int? userId)
    {
        await _repository.SoftDeleteAsync(id, userId ?? 0);
    }

    /// <summary>
    /// Trả về danh sách rút gọn cho các Dropdown khác
    /// </summary>
    public async Task<List<LookupDto>> GetLookupAsync()
    {
        var entities = await _repository.GetAllActiveAsync();
        return entities.Select(x => new LookupDto
        {
            Id = x.Id,
            Ten = x.TenQuyTac
        }).ToList();
    }
}