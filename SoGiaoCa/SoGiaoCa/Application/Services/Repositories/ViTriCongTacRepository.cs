using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SoGiaoCa.Infrastructure.Repositories
{
    public class ViTriCongTacRepository : IViTriCongTacRepository
    {
        private readonly IDbContextFactory<SGCDbContext> _contextFactory;

        public ViTriCongTacRepository(IDbContextFactory<SGCDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        /// <summary>
        /// Lấy tất cả các vị trí công tác đang hoạt động (Status != 20)
        /// </summary>
        public async Task<List<ViTriCongTac>> GetAllActiveAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.ViTriCongTacs
                .Where(x => x.Status != 20)
                .AsNoTracking() // Tối ưu bộ nhớ cho danh sách chỉ đọc
                .OrderBy(x => x.TenViTri)
                .ToListAsync();
        }

        /// <summary>
        /// Lấy chi tiết một vị trí theo ID
        /// </summary>
        public async Task<ViTriCongTac?> GetByIdAsync(int id)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.ViTriCongTacs
                .FirstOrDefaultAsync(x => x.Id == id && x.Status != 20);
        }

        /// <summary>
        /// Thêm mới và tự động lưu thay đổi
        /// </summary>
        public async Task<ViTriCongTac> AddAsync(ViTriCongTac entity)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            await context.ViTriCongTacs.AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// Cập nhật và tự động lưu thay đổi
        /// </summary>
        public async Task<ViTriCongTac> UpdateAsync(ViTriCongTac entity)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            context.ViTriCongTacs.Update(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        /// <summary>
        /// Xóa mềm vị trí công tác
        /// </summary>
        public async Task SoftDeleteAsync(int id, int userId)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var entity = await context.ViTriCongTacs.FindAsync(id);
            if (entity != null)
            {
                entity.Status = 20; // Mã trạng thái xóa mềm đã thống nhất
                entity.IsActive = false;
                entity.ModifiedBy = userId;
                entity.ModifiedDate = DateTime.Now;

                context.ViTriCongTacs.Update(entity);
                await context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Kiểm tra tên vị trí đã tồn tại chưa (tránh trùng lặp)
        /// </summary>
        public async Task<bool> IsTenViTriUniqueAsync(string tenViTri, int id = 0)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            // Chuẩn hóa chuỗi trước khi so sánh
            var normalizedName = tenViTri.Trim().ToLower();

            return await context.ViTriCongTacs
                .AnyAsync(x => x.TenViTri.ToLower() == normalizedName
                               && x.Id != id
                               && x.Status != 20);
        }
    }
}