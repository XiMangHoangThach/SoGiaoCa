using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.DangKyDocHai;
using SoGiaoCa.Application.DTOs.ViTriCongTac;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Application;



public class LinhDocHaiService : ILinhDocHaiService
{
    private readonly IDbContextFactory<SGCDbContext> _dbFactory;
    private readonly IMasterDataCache _masterCache;

    public LinhDocHaiService(IDbContextFactory<SGCDbContext> dbFactory, IMasterDataCache masterCache)
    {
        _dbFactory = dbFactory;
        _masterCache = masterCache;
    }

    public async Task<DangKyLinhDocHaiDto> GetFormDangKyAsync(int viTriId, int thang, int nam, CancellationToken ct = default)
    {
        using var context = await _dbFactory.CreateDbContextAsync(ct);
        string kyLuong = $"{thang:D2}/{nam}";

        // 1. Lấy tất cả vị trí công tác từ bảng phân quyền, sắp xếp theo DoUuTien của bảng đó
        var dsViTriPhanQuyen = await context.PersonViTriCongTacKipTrucVaiTros
            .Where(x => x.IsActive)
            .Include(x => x.ViTriCongTac)
            .OrderBy(x => x.DoUuTien) // Ưu tiên bé nhất lên đầu (ví dụ: 1, 2, 3...)
            .Select(x => new ViTriCongTacViewModel
            {
                Id = x.ViTriCongTacId,
                TenViTri = x.ViTriCongTac.TenViTri,
                DoUuTien = x.DoUuTien
            })
            .ToListAsync(ct);

        // Group lại để tránh trùng vị trí nếu nhiều người cùng trực 1 chỗ
        var dsViTriUnique = dsViTriPhanQuyen
            .GroupBy(x => x.Id)
            .Select(g => g.First())
            .ToList();

        // 2. Xác định vị trí mục tiêu: Nếu viTriId == 0 thì lấy thằng có DoUuTien thấp nhất
        int targetId = viTriId;
        if (targetId == 0 && dsViTriUnique.Any())
        {
            targetId = dsViTriUnique.First().Id;
        }

        var result = new DangKyLinhDocHaiDto
        {
            KyTinhLuong = kyLuong,
            SelectedViTriId = targetId,
            DanhSachViTri = dsViTriUnique,
            TenViTri = dsViTriUnique.FirstOrDefault(x => x.Id == targetId)?.TenViTri ?? ""
        };

        // 3. Lấy danh mục vật tư kỳ này
        var danhMucVatTu = await context.DanhMucVatTuDocHais
            .Where(x => x.Thang == thang && x.Nam == nam && x.IsActive)
            .Select(v => new VatTuLinhChiTietDto
            {
                VatTuId = v.Id,
                TenVatTu = v.TenVatTu,
                DonGiaSnapshot = v.DonGia,
                SoLuong = 0
            }).ToListAsync(ct);

        // 4. Lấy danh sách nhân sự thuộc vị trí này
        var personIds = await context.PersonViTriCongTacKipTrucVaiTros
            .Where(x => x.ViTriCongTacId == targetId && x.IsActive)
            .Select(x => x.PersonId).ToListAsync(ct);

        foreach (var pId in personIds)
        {
            // TÌM DỮ LIỆU ĐÃ LƯU TẠI VỊ TRÍ NÀY (Để không bị mất form sau khi Save)
            var existing = await context.LinhDocHais
                .Include(x => x.ChiTietLinhDocHais)
                .FirstOrDefaultAsync(l => l.KyTinhLuong == kyLuong && l.CaNhanId == pId && l.ViTriLinhId == targetId && l.IsActive, ct);

            // Chống lĩnh trùng: Nếu đã lĩnh ở vị trí khác thì bỏ qua
            bool daLinhNoiKhac = await context.LinhDocHais
                .AnyAsync(l => l.KyTinhLuong == kyLuong && l.CaNhanId == pId && l.ViTriLinhId != targetId && l.IsActive, ct);
            if (daLinhNoiKhac) continue;

            var pCache = _masterCache.GetPersonFromCache(pId);
            if (pCache == null) continue;

            var dinhMuc = await context.DinhMucDocHaiNhanSus.FirstOrDefaultAsync(d => d.CaNhanId == pId && d.IsActive, ct);

            // Tính công từ LichTrucThucTe
            decimal soCong = await context.LichTrucThucTes
                .Where(l => l.NhanSuThucTeId == pId && l.NgayTruc.Month == thang && l.NgayTruc.Year == nam && l.IsActive)
                .CountAsync(ct);

            // Hiện những người có công thực tế HOẶC những người đã có bản ghi lưu (để sửa)
            if (soCong > 0 || existing != null)
            {
                result.Rows.Add(new NhanSuLinhDocHaiDto
                {
                    CaNhanId = pId,
                    FullName = pCache.FullName,
                    TitleName = pCache.TitleName,
                    MucHuongDocHai = dinhMuc?.MucHuongDocHai ?? 0,
                    DonGiaDinhMuc = dinhMuc?.DonGia ?? 0,
                    SoNgayCongDocHai = soCong,
                    VatTuChiTiets = danhMucVatTu.Select(v => new VatTuLinhChiTietDto
                    {
                        VatTuId = v.VatTuId,
                        TenVatTu = v.TenVatTu,
                        DonGiaSnapshot = v.DonGiaSnapshot,
                        // Nạp lại số lượng đã lưu nếu có
                        SoLuong = existing?.ChiTietLinhDocHais.FirstOrDefault(d => d.VatTuId == v.VatTuId)?.SoLuong ?? 0
                    }).ToList()
                });
            }
        }
        return result;
    }

    public async Task<DataReturn> SaveDangKyAsync(DangKyLinhDocHaiDto data, int userId, string gid, CancellationToken ct = default)
    {
        if (!data.IsHopLe) return new DataReturn { Success = false, Message = "Vượt định mức nhóm!" };
        if (!Guid.TryParse(gid, out Guid sessionId)) sessionId = Guid.Empty;

        using var context = await _dbFactory.CreateDbContextAsync(ct);
        using var trans = await context.Database.BeginTransactionAsync(ct);
        try
        {
            foreach (var row in data.Rows)
            {
                // Tìm bản ghi cũ gắn với vị trí này để ghi đè (Update)
                var existing = await context.LinhDocHais
                    .Include(x => x.ChiTietLinhDocHais)
                    .FirstOrDefaultAsync(x => x.KyTinhLuong == data.KyTinhLuong && x.CaNhanId == row.CaNhanId && x.ViTriLinhId == data.SelectedViTriId, ct);

                if (existing != null)
                {
                    context.ChiTietLinhDocHais.RemoveRange(existing.ChiTietLinhDocHais);
                    existing.TongTienHangDaLinh = row.TongTienDangKyThucTe;
                    existing.TongTienHangConThuaThieu = existing.TongTienDuocHuong - row.TongTienDangKyThucTe;
                    existing.ModifiedBy = userId;
                    existing.ModifiedDate = DateTime.Now;
                }
                else
                {
                    existing = new LinhDocHai
                    {
                        KyTinhLuong = data.KyTinhLuong,
                        CaNhanId = row.CaNhanId,
                        ViTriLinhId = data.SelectedViTriId ?? 0,
                        MucHuongDocHai = (int)row.MucHuongDocHai,
                        SoNgayCongDocHaiThucTe = row.SoNgayCongDocHai,
                        TongTienDuocHuong = row.TongTienDinhMuc,
                        TongTienHangDaLinh = row.TongTienDangKyThucTe,
                        TongTienHangConThuaThieu = row.TongTienDinhMuc - row.TongTienDangKyThucTe,
                        TrangThaiQuyetToan = "HoanThanh",
                        CreatedBy = userId,
                        SessionId = sessionId
                    };
                    context.LinhDocHais.Add(existing);
                }

                await context.SaveChangesAsync(ct);

                foreach (var vt in row.VatTuChiTiets.Where(v => v.SoLuong > 0))
                {
                    context.ChiTietLinhDocHais.Add(new ChiTietLinhDocHai
                    {
                        LinhDocHaiID = existing.Id,
                        VatTuId = vt.VatTuId,
                        SoLuong = vt.SoLuong,
                        DonGia = vt.DonGiaSnapshot,
                        ThanhTien = vt.ThanhTien,
                        CreatedBy = userId,
                        SessionId = sessionId
                    });
                }
            }
            await context.SaveChangesAsync(ct);
            await trans.CommitAsync(ct);
            return new DataReturn { Success = true, Message = "Cập nhật đăng ký thành công!" };
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync(ct);
            return new DataReturn { Success = false, Message = ex.Message };
        }
    }
}