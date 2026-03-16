using AutoMapper;
using SoGiaoCa.Application.DTOs.CauHinhCa;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Interfaces.Services;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Application.Services.Application
{
    public class CauHinhCaService : ICauHinhCaService
    {
        private readonly ICauHinhCaRepository _repository;
        private readonly IMapper _mapper;

        public CauHinhCaService(ICauHinhCaRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        // Giả định hàm lấy User Id
        private int GetCurrentUserId(int defaultId = 1) => defaultId;

        public async Task<List<CauHinhCaViewModel>> GetActiveAsync()
        {
            var entities = await _repository.GetAllActiveAsync();
            // Ánh xạ sang ViewModel (cần cấu hình AutoMapper)
            var viewModels = _mapper.Map<List<CauHinhCaViewModel>>(entities);

            // Bổ sung các trường tính toán
            //foreach (var vm in viewModels)
            //{
            //    vm.IsActive = (vm.s == 1); // Giả định Status=1 là Active
            //}
            return viewModels;
        }

        public async Task<CauHinhCaFormModel?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.Status == 20) return null; // Không lấy ca đã xóa

            var formModel = _mapper.Map<CauHinhCaFormModel>(entity);
            formModel.IsActive = (entity.Status == 1); // Gán trạng thái

            return formModel;
        }

        public async Task<int> SaveAsync(CauHinhCaFormModel model)
        {
            if (await _repository.IsMaCaUniqueAsync(model.MaCa, model.Id))
            {
                throw new InvalidOperationException($"Mã Ca '{model.MaCa}' đã tồn tại.");
            }

            CauHinhCa entity;

            if (model.Id == 0) // Thêm mới
            {
                entity = _mapper.Map<CauHinhCa>(model);
                entity.CreatedDate = DateTime.Now;
                entity.CreatedBy = model.UserId;
                entity.IsActive = model.IsActive?? false;
                entity.Status = model.Status ;
                // Cần gán SessionId nếu entity có trường này
                // entity.SessionId = model.SessionId;

                entity = await _repository.AddAsync(entity);
            }
            else // Cập nhật
            {
                entity = await _repository.GetByIdAsync(model.Id)
                                 ?? throw new KeyNotFoundException($"Cấu hình ca ID {model.Id} không tồn tại.");

                _mapper.Map(model, entity);
                entity.ModifiedDate = DateTime.Now;
                entity.ModifiedBy = model.UserId;
                entity.Status = model.Status;
                entity.IsActive = model.IsActive??false;

                await _repository.UpdateAsync(entity);
            }

            await _repository.SaveChangesAsync();
            return entity.Id;
        }

        public async Task SoftDeleteAsync(int id, int? UserId, short softDeleteStatusCode = 20)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null || entity.Status == 20) return;

            entity.Status = softDeleteStatusCode;
            entity.ModifiedDate = DateTime.Now;
            //entity.ModifiedBy = GetCurrentUserId(); // Gán user ID thực tế

            await _repository.UpdateAsync(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
