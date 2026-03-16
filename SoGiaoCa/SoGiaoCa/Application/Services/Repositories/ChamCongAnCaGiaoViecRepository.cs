using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using SoGiaoCa.Application.DTOs.ChamCongAnCaGiaoViec;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Repositories;



public class ChamCongAnCaGiaoViecRepository : IChamCongAnCaGiaoViecRepository
{
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    public ChamCongAnCaGiaoViecRepository(IDbContextFactory<SGCDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<bool> SaveIntegrationDataAsync(List<ChamCongAnCaGiaoViecViewModel> data, int userId, int caId, DateTime ngayTruc)
    {
        using var context = await _contextFactory.CreateDbContextAsync();
        using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            DateTime dateOnly = ngayTruc.Date;
            var now = DateTime.Now;

            // 1. Xóa dữ liệu cũ để ghi đè (Tránh trùng lặp khi sửa)
            var oldRecords = context.DuLieuChamCongs.Where(x => x.NgayChamCong.Date == dateOnly && x.MaCaId == caId);
            context.DuLieuChamCongs.RemoveRange(oldRecords);

            // Xóa tương tự cho Ăn ca và Giao việc nếu cần...

            // 2. Ghi dữ liệu mới
            foreach (var item in data.Where(x => x.IsDiLam))
            {
                // Lưu Chấm công (Gồm ID loại công để tính lương)
                context.DuLieuChamCongs.Add(new DuLieuChamCong
                {
                    NhanSuId = item.NhanSuId,
                    NgayChamCong = dateOnly,
                    MaCaId = caId,
                    LoaiCongId = item.LoaiCongId,
                    CreatedBy = userId,
                    CreatedDate = now,
                    IsActive = true
                });

                // Lưu Giao việc
                if (item.DanhSachViec != null)
                {
                    foreach (var v in item.DanhSachViec)
                    {
                        context.GiaoViecs.Add(new GiaoViec
                        {
                            NguoiThucHienId = item.NhanSuId,
                            NoiDungGiaoViec = v.NoiDung,
                            GioBatDau = dateOnly,
                            NguoiGiaoId = userId,
                            CreatedBy = userId
                        });
                    }
                }

                // Lưu Ăn ca (Nếu tích chọn)
                if (item.IsAnCa)
                {
                    context.DangKyAnCaChiTiets.Add(new DangKyAnCaChiTiet
                    {
                        PersonId = item.NhanSuId,
                        NgayDangKy = dateOnly,
                        MaCaId = caId,
                        SoSuatAn = 1,
                        CreatedBy = userId
                    });
                }
            }

            await context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            return false;
        }
    }
}