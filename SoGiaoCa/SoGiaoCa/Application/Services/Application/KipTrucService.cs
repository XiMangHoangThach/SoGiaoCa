
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.KipTruc;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System.Linq;
namespace SoGiaoCa.Application.Services.Application;



public class KipTrucService : IKipTrucService
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public KipTrucService(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<KipTrucViewModel>> GetAllAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.KipTrucs
            .Include(x => x.QuyTacXoayCa)
            .Select(x => new KipTrucViewModel
            {
                Id = x.Id,
                MaKip = x.MaKip,
                TenKip = x.TenKip,
                QuyTacXoayCaId = x.QuyTacXoayCaId,
                TenQuyTac = x.QuyTacXoayCa != null ? x.QuyTacXoayCa.TenQuyTac : string.Empty,
                NgayBatDauChuKy = x.NgayBatDauChuKy,
                Description = x.Description
            })
            .ToListAsync();
    }

    public async Task<KipTrucFormModel?> GetByIdForEditAsync(int id)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var x = await context.KipTrucs.FindAsync(id);
        if (x == null) return null;

        return new KipTrucFormModel
        {
            Id = x.Id,
            MaKip = x.MaKip,
            TenKip = x.TenKip,
            QuyTacXoayCaId = x.QuyTacXoayCaId,
            NgayBatDauChuKy = x.NgayBatDauChuKy,
            Description = x.Description
        };
    }

    public async Task<bool> SaveAsync(KipTrucFormModel model, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        KipTruc? entity;

        if (model.Id == 0)
        {
            entity = new KipTruc { CreatedBy = userId };
            context.KipTrucs.Add(entity);
        }
        else
        {
            entity = await context.KipTrucs.FindAsync(model.Id);
            if (entity == null) return false;
        }

        entity.MaKip = model.MaKip;
        entity.TenKip = model.TenKip;
        entity.QuyTacXoayCaId = model.QuyTacXoayCaId;
        entity.NgayBatDauChuKy = model.NgayBatDauChuKy?? DateTime.Now;
        entity.Description = model.Description; // Map vào thuộc tính của BaseEntity

        entity.ModifiedBy = userId;
        entity.UpdateTimestamp();

        return await context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        var entity = await context.KipTrucs.FindAsync(id);
        if (entity == null) return false;

        // Nếu hệ thống dùng Soft Delete thì set IsActive = false, ở đây tôi dùng Remove theo logic DB
        context.KipTrucs.Remove(entity);
        return await context.SaveChangesAsync() > 0;
    }

    public async Task<List<LookupDto>> GetLookupAsync()
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        return await context.KipTrucs
            .Where(x => x.IsActive)
            .Select(x => new LookupDto
            {
                Id = x.Id,
                Ten= x.TenKip
            })
            .ToListAsync();
    }
}