using AutoMapper;
using SoGiaoCa.Application.DTOs.LoaiCong;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application
{
    public class LoaiCongService : ILoaiCongService
    {
        private readonly ILoaiCongRepository _repository;
        private readonly IMapper _mapper;

        public LoaiCongService(ILoaiCongRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // 1. READ (Danh sách)
        public async Task<List<LoaiCongViewModel>> GetAllActiveAsync()
        {
            var entities = await _repository.GetAllActiveAsync();
            // ⭐️ Ánh xạ Entity -> ViewModel ⭐️
            return _mapper.Map<List<LoaiCongViewModel>>(entities);
        }

        // 2. READ (Lấy 1 bản ghi cho Edit Form)
        public async Task<LoaiCongFormModel> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Không tìm thấy Loại Công có ID: {id}");

            // ⭐️ Ánh xạ Entity -> FormModel ⭐️
            return _mapper.Map<LoaiCongFormModel>(entity);
        }

        // 3. CREATE/UPDATE (Lưu)
        public async Task<LoaiCongFormModel> SaveAsync(LoaiCongFormModel model)
        {
            LoaiCong entity;
            var currentUserId = model.UserId ?? 0;

            if (model.Id > 0)
            {
                // UPDATE
                entity = await _repository.GetByIdAsync(model.Id);
                if (entity == null) throw new KeyNotFoundException("Không tìm thấy Loại Công để cập nhật.");

                // Ánh xạ FormModel lên Entity đã có
                _mapper.Map(model, entity);

                // ⭐️ Cập nhật BaseEntity fields cho UPDATE ⭐️
                entity.ModifiedBy = currentUserId;
                entity.IsDiLam = model.IsDiLam ?? false;
                entity.IsActive = model.IsActive ?? true;
                entity.UpdateTimestamp();

                await _repository.UpdateAsync(entity);
            }
            else
            {
                // CREATE
                // Ánh xạ FormModel sang Entity mới (sẽ lấy các trường nghiệp vụ)
                entity = _mapper.Map<LoaiCong>(model);

                // ⭐️ Khởi tạo các trường BaseEntity cho CREATE ⭐️
                entity.CreatedBy = currentUserId;
                entity.ModifiedBy = currentUserId;
                entity.SessionId = model.SessionId;
                entity.Status = 1;
                entity.IsActive = model.IsActive ?? true;
                entity.IsDiLam = model.IsDiLam ?? false;
                try
                {
                    await _repository.AddAsync(entity);
                }
                catch (Exception ex)
                {

                    throw ex;
                }
                

            }

            model.Id = entity.Id;
            return model;
        }

        // 4. DELETE (Xóa mềm)
        public async Task SoftDeleteAsync(int id, int? userId)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            // Xử lý Xóa mềm
            entity.Status = 2; // Giả sử Status = 2 là Đã xóa mềm
            entity.ModifiedBy = userId ?? 0;
            entity.UpdateTimestamp();

            await _repository.UpdateAsync(entity);
        }
    }
}
