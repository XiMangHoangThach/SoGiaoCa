using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.DTOs.ChucDanhToChucCaNhanCache;
using SoGiaoCa.Application.DTOs.Person;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;

namespace SoGiaoCa.Application.Services.Application;
public class ChamCongAnCaGiaoViecService : IChamCongAnCaGiaoViecService
{
    private readonly IDbContextFactory<SGCDbContext> _factory;
    private readonly IMasterDataCache _masterCache;

    public ChamCongAnCaGiaoViecService(
        IDbContextFactory<SGCDbContext> factory,
        IMasterDataCache masterCache)
    {
        _factory = factory;
        _masterCache = masterCache;
    }

    /// <summary>
    /// Lấy danh sách cấu hình ca (Ca 1, Ca 2, Ca 3...) để hiển thị Dropdown chọn ca
    /// </summary>
    public async Task<List<CauHinhCa>> GetDanhSachCauHinhCaAsync()
    {
        using var context = await _factory.CreateDbContextAsync();
        return await context.CauHinhCas
            .Where(x => x.IsActive)
            .OrderBy(x => x.ThuTu)
            .ToListAsync();
    }

    /// <summary>
    /// Lấy tên ca hiện tại dựa trên giờ hệ thống (Logic đơn giản)
    /// </summary>
    public async Task<string> GetDanhSachCaHienTai()
    {
        // Logic tạm thời: Lấy ca đầu tiên tìm thấy
        using var context = await _factory.CreateDbContextAsync();
        var ca = await context.CauHinhCas.FirstOrDefaultAsync(x => x.IsActive);
        return ca?.TenCa ?? "Chưa cấu hình ca";
    }

    /// <summary>
    /// Lấy danh sách nhân sự mặc định của Ca trực (Dựa trên Lịch Trực Mặc Định trong DB)
    /// </summary>
    public async Task<List<PersonDto>> GetDanhSachNhanSuCungKipAsync(int caId)
    {
        using var context = await _factory.CreateDbContextAsync();

        // 1. Lấy danh sách ID nhân sự và ID vị trí từ bảng Lịch Trực Mặc Định
        // Cần Include ViTriCongTac để hiển thị tên vị trí
        var lichMacDinh = await context.LichTrucMacDinhs
            .Include(x => x.ViTriCongTac)
            .Where(x => x.MaCaId == caId && x.IsActive)
            .ToListAsync();

        var result = new List<PersonDto>();

        // 2. Duyệt qua từng dòng lịch và lấy thông tin chi tiết từ Cache
        foreach (var item in lichMacDinh)
        {
            var personInfo = _masterCache.GetPersonFromCache(item.NhanSuId);

            result.Add(new PersonDto
            {
                Id = item.NhanSuId,
                // Nếu PersonInfo null thì hiện tên tạm
                FullName = personInfo?.FullName ?? $"Nhân sự #{item.NhanSuId}",

           
                // Lấy tên vị trí từ DB Local (Vì đây là vị trí trực, không phải chức danh)
                TenViTri = item.ViTriCongTac?.TenViTri ?? "Vị trí chưa định nghĩa",

                // Lấy OrgId từ Cache để phục vụ logic lọc nếu cần
                OrganizationId = personInfo?.OrganizationId ?? 0
            });
        }

        return result;
    }

    /// <summary>
    /// Tìm kiếm nhân sự làm bù (Tìm trong Cache MasterData)
    /// </summary>
    public async Task<List<PersonDto>> SearchNhanSuLamBuAsync(string keyword, int? donViId)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return new List<PersonDto>();

        // 1. Tìm kiếm nhanh trên RAM (MasterCache)
        var candidates = _masterCache.SearchPeople(keyword, limit: 20);

        // 2. Lọc và Map sang PersonDto
        // (Có thể thêm .Where(x => x.OrganizationId == donViId) nếu muốn chặn tìm ngoài đơn vị)
        var result = candidates
            .Select(x => new PersonDto
            {
                Id = x.PersonId,
                FullName = x.FullName ?? "N/A",


                // Với người làm bù, ta hiển thị Chức Danh (Title) vì họ chưa có Vị Trí Trực cụ thể
                TenViTri = x.TitleName?? "Nhân sự bổ sung",

                OrganizationId = x.OrganizationId 
            })
            .ToList();

        return result;
    }
}
