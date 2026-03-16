using SoGiaoCa.Application.DTOs.PersonViTriCongTacKipTrucVaiTro;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Services.Application;

public class PersonViTriCongTacKipTrucVaiTroService : IPersonViTriCongTacKipTrucVaiTroService
{
    private readonly IPersonViTriCongTacKipTrucVaiTroRepository _repository;
    private readonly IMasterDataCache _masterCache;

    public PersonViTriCongTacKipTrucVaiTroService(
        IPersonViTriCongTacKipTrucVaiTroRepository repository,
        IMasterDataCache masterCache)
    {
        _repository = repository;
        _masterCache = masterCache;
    }

    public async Task<List<PersonViTriCongTacKipTrucVaiTroViewModel>> GetAllAsync()
    {
        // 1. Lấy danh sách thực thể từ Database (đã Include ViTri, VaiTro, CapQuanLy, KipTruc)
        var entities = await _repository.GetAllWithDetailsAsync();

        // 2. Map và kết hợp dữ liệu từ MasterCache
        var result = entities.Select(e =>
        {
            // Tìm thông tin nhân sự trong RAM Cache bằng PersonId
            var personInfo = _masterCache.AllPeople.FirstOrDefault(x => x.PersonId == e.PersonId);

            return new PersonViTriCongTacKipTrucVaiTroViewModel
            {
                Id = e.Id,
                PersonId = e.PersonId,
                TenNhanVien = personInfo?.FullName ?? "N/A",
                TenDonVi = personInfo?.OrganizationName ?? "N/A",

                ViTriCongTacId = e.ViTriCongTacId,
                TenViTri = e.ViTriCongTac?.TenViTri ?? string.Empty,

                VaiTroId = e.VaiTroId,
                TenVaiTro = e.VaiTro?.TenVaiTro ?? string.Empty,

                CapQuanLyId = e.CapQuanLyId,
                TenCapQuanLy = e.CapQuanLy?.TenCapQuanLy ?? string.Empty,

                // ⭐️ Bổ sung thông tin Kíp trực
                KipTrucId = e.KipTrucId,
                TenKip = e.KipTruc?.TenKip ?? "Chưa gán kíp",

                DoUuTien = e.DoUuTien,
                CreatedDate = e.CreatedDate,
                Description = e.Description,
                IsActive = e.IsActive
            };
        }).ToList();

        return result;
    }

    public async Task<PersonViTriCongTacKipTrucVaiTroFormModel?> GetByIdForEditAsync(int id)
    {
        var e = await _repository.GetByIdAsync(id);
        if (e == null) return null;

        var personInfo = _masterCache.AllPeople.FirstOrDefault(x => x.PersonId == e.PersonId);

        return new PersonViTriCongTacKipTrucVaiTroFormModel
        {
            Id = e.Id,
            PersonId = e.PersonId,
            TenNhanVien = personInfo?.FullName, // Trả về để hiển thị trên Label Form
            ViTriCongTacId = e.ViTriCongTacId,
            VaiTroId = e.VaiTroId,
            CapQuanLyId = e.CapQuanLyId,
            KipTrucId = e.KipTrucId, // ⭐️ Map trường mới
            DoUuTien = e.DoUuTien,
            Description = e.Description,
            SessionId = e.SessionId
        };
    }

    public async Task SaveAsync(PersonViTriCongTacKipTrucVaiTroFormModel model)
    {
        try
        {
            if (model.Id == 0)
            {
                // Logic Thêm mới
                var entity = new PersonViTriCongTacKipTrucVaiTro
                {
                    PersonId = model.PersonId,
                    ViTriCongTacId = model.ViTriCongTacId,
                    VaiTroId = model.VaiTroId,
                    CapQuanLyId = model.CapQuanLyId,
                    KipTrucId = model.KipTrucId, // ⭐️ Map trường mới
                    DoUuTien = model.DoUuTien,
                    Description = model.Description,
                    CreatedBy = model.UserId,
                    ModifiedBy = model.UserId,
                    SessionId = model.SessionId
                };
                await _repository.AddAsync(entity);
            }
            else
            {
                // Logic Cập nhật
                var entity = await _repository.GetByIdAsync(model.Id);
                if (entity != null)
                {
                    entity.PersonId = model.PersonId;
                    entity.ViTriCongTacId = model.ViTriCongTacId;
                    entity.VaiTroId = model.VaiTroId;
                    entity.CapQuanLyId = model.CapQuanLyId;
                    entity.KipTrucId = model.KipTrucId; // ⭐️ Map trường mới
                    entity.DoUuTien = model.DoUuTien;
                    entity.Description = model.Description;
                    entity.ModifiedBy = model.UserId;
                    entity.SessionId = model.SessionId;

                    entity.UpdateTimestamp(); // Cập nhật ModifiedDate

                    await _repository.UpdateAsync(entity);
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception($"Lỗi khi lưu phân quyền vị trí: {ex.Message}");
        }
    }

    public async Task SoftDeleteAsync(int id, int? userId)
    {
        await _repository.SoftDeleteAsync(id, userId);
    }
}
