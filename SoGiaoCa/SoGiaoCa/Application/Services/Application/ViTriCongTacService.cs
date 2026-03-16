using AutoMapper;
using SoGiaoCa.Application.DTOs.Common;
using SoGiaoCa.Application.DTOs.ViTriCongTac;
using SoGiaoCa.Application.Interfaces.ApplicationServices;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Services.Application
{
    public class ViTriCongTacService : IViTriCongTacService
    {
        private readonly IViTriCongTacRepository _repository;
        private readonly IMapper _mapper;
        // ⭐️ Sử dụng MasterDataCache để lấy dữ liệu tổ chức từ RAM
        private readonly IMasterDataCache _masterCache;

        public ViTriCongTacService(
            IViTriCongTacRepository repository,
            IMapper mapper,
            IMasterDataCache masterCache)
        {
            _repository = repository;
            _mapper = mapper;
            _masterCache = masterCache;
        }

        public async Task<List<ViTriCongTacViewModel>> GetActiveAsync()
        {
            // 1. Lấy thực thể từ DB
            var entities = await _repository.GetAllActiveAsync();

            // 2. Lấy danh sách tổ chức từ RAM Cache
            var orgs = _masterCache.GetOrganizations();

            // 3. Map thủ công từng trường
            return entities.Select(x => new ViTriCongTacViewModel
            {
                Id = x.Id,
                TenViTri = x.TenViTri,
                ToChucId = x.ToChucId,
              
                // Lấy tên từ Cache, nếu không thấy để "N/A"
                TenToChuc = orgs.FirstOrDefault(o => o.Id == x.ToChucId)?.Name ?? "N/A",
                Description = x.Description,
                IsActive = x.IsActive
            }).ToList();
        }

        public async Task<ViTriCongTacViewModel?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return null;

            var viewModel = _mapper.Map<ViTriCongTacViewModel>(entity);

            // Tra cứu tên tổ chức từ Cache
            if (entity.ToChucId != 0)
            {
                var orgInfo = _masterCache.SearchPeople("")
                    .FirstOrDefault(x => x.OrganizationId == entity.ToChucId);

                viewModel.TenToChuc = orgInfo?.OrganizationName ?? "Không xác định";
            }

            return viewModel;
        }

        public async Task<int> SaveAsync(ViTriCongTacFormModel model)
        {
            // Kiểm tra trùng tên (Validation)
            if (await _repository.IsTenViTriUniqueAsync(model.TenViTri, model.Id))
            {
                throw new InvalidOperationException($"Tên vị trí '{model.TenViTri}' đã tồn tại trong hệ thống.");
            }

            try
            {
                if (model.Id == 0)
                {
                    // Thêm mới
                    var entity = _mapper.Map<ViTriCongTac>(model);
                    entity.CreatedDate = DateTime.Now;
                    entity.ModifiedDate = DateTime.Now;
                    entity.CreatedBy = model.UserId;
                    entity.ModifiedBy = model.UserId;
                    entity.Status = 1;
                    entity.IsActive = true;
                    entity.SessionId = model.SessionId;

                    // Repo tự gọi SaveChangesAsync bên trong
                    await _repository.AddAsync(entity);
                    return entity.Id;
                }
                else
                {
                    // Cập nhật
                    var entity = await _repository.GetByIdAsync(model.Id);
                    if (entity == null) throw new KeyNotFoundException("Không tìm thấy vị trí để cập nhật.");

                    _mapper.Map(model, entity);
                    entity.ModifiedDate = DateTime.Now;
                    entity.ModifiedBy = model.UserId;

                    // Repo tự gọi SaveChangesAsync bên trong
                    await _repository.UpdateAsync(entity);
                    return entity.Id;
                }
            }
            catch (Exception ex)
            {
                var message = ex.InnerException?.Message ?? ex.Message;
                throw new Exception($"Lỗi lưu dữ liệu: {message}");
            }
        }

        public async Task SoftDeleteAsync(int id, int? UserId, int softDeleteStatusCode = 20)
        {
            // Gọi trực tiếp hàm xóa mềm ở Repo (đã có logic SaveChanges)
            await _repository.SoftDeleteAsync(id, UserId ?? 0);
        }

        public async Task<List<LookupDto>> GetLookupAsync()
        {
            var entities = await _repository.GetAllActiveAsync();
            return entities.Select(e => new LookupDto
            {
                Id = e.Id,
                Ten = e.TenViTri
            }).ToList();
        }
    }
}