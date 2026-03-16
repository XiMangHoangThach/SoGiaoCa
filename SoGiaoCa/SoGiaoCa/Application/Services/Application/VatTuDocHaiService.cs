using SoGiaoCa.Application.DTOs.DanhMucVatTuDocHai;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application;



public class VatTuDocHaiService : IVatTuDocHaiService
{
    private readonly IVatTuDocHaiRepository _repo;

    public VatTuDocHaiService(IVatTuDocHaiRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<VatTuDocHaiDto>> GetListAsync(int thang, int nam, CancellationToken ct = default)
    {
        var data = await _repo.GetByTimeAsync(thang, nam, ct);

        return data.Select(x => new VatTuDocHaiDto
        {
            Id = x.Id,
            MaVatTu = x.MaVatTu,
            TenVatTu = x.TenVatTu,
            DonViTinh = x.DonViTinh,
            TenDonViTinh = x.DonViTinh switch
            {
                1 => "Hộp",
                2 => "Cái",
                3 => "Kg",
                4 => "Lần",
                _ => "Khác"
            },
            DonGia = x.DonGia,
            Thang = x.Thang,
            Nam = x.Nam,
            SessionId = x.SessionId,
            Description = x.Description
        }).ToList();
    }

    public async Task<bool> SaveAsync(VatTuDocHaiDto dto, int userId, string gid, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.MaVatTu) || string.IsNullOrWhiteSpace(dto.TenVatTu))
            return false;

        DanhMucVatTuDocHai entity;

        if (dto.Id > 0)
        {
            entity = await _repo.GetByIdAsync(dto.Id, ct);
            if (entity == null) return false;
        }
        else
        {
            entity = new DanhMucVatTuDocHai();
            entity.CreatedBy = userId; // Lưu vào DB là string nhưng tham số truyền vào là int
            entity.CreatedDate = DateTime.Now;
            entity.IsActive = true;
        }

        entity.MaVatTu = dto.MaVatTu;
        entity.TenVatTu = dto.TenVatTu;
        entity.DonViTinh = dto.DonViTinh;
        entity.DonGia = dto.DonGia;
        entity.Thang = dto.Thang;
        entity.Nam = dto.Nam;
        if (Guid.TryParse(gid, out Guid parsedGuid))
        {
            entity.SessionId = parsedGuid;
        }
        else
        {
            // Nếu Gid không phải định dạng Guid, bạn có thể tạo Guid mới hoặc để null
            entity.SessionId = Guid.Empty;
        }

        entity.ModifiedBy = userId;
        entity.ModifiedDate = DateTime.Now;
        entity.Description = dto.Description;

        return await _repo.UpsertAsync(entity, ct);
    }

    public async Task<bool> CopyFromLastMonthAsync(int toThang, int toNam, int userId, string gid, CancellationToken ct = default)
    {
        var targetDate = new DateTime(toNam, toThang, 1).AddMonths(-1);
        int fromThang = targetDate.Month;
        int fromNam = targetDate.Year;

        var sourceList = await _repo.GetByTimeAsync(fromThang, fromNam, ct);
        if (sourceList == null || !sourceList.Any())
            return false;

        var currentData = await _repo.GetByTimeAsync(toThang, toNam, ct);
        if (currentData.Any())
            throw new Exception($"Dữ liệu tháng {toThang}/{toNam} đã tồn tại.");
        if (!Guid.TryParse(gid, out Guid sessionIdGuid))
        {
            // Nếu gid không đúng định dạng Guid, có thể dùng Guid rỗng hoặc ném lỗi tùy nghiệp vụ
            sessionIdGuid = Guid.Empty;
        }
        var newItems = sourceList.Select(x => new DanhMucVatTuDocHai
        {
            MaVatTu = x.MaVatTu,
            TenVatTu = x.TenVatTu,
            DonViTinh = x.DonViTinh,
            DonGia = x.DonGia,
            Thang = toThang,
            Nam = toNam,
            SessionId = sessionIdGuid,
            CreatedBy = userId,
            CreatedDate = DateTime.Now,
            IsActive = true,
            Description = $"Kế thừa từ tháng {fromThang}/{fromNam}"
        }).ToList();

        return await _repo.AddRangeAsync(newItems, ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        return await _repo.DeleteAsync(id, ct);
    }
}