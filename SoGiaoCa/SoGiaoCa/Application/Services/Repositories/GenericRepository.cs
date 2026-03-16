using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System;

namespace SoGiaoCa.Application.Services.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly IDbContextFactory<SGCDbContext> _contextFactory;

        public GenericRepository(IDbContextFactory<SGCDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // ----------------------------------------------------
        // TRIỂN KHAI CÁC PHƯƠNG THỨC CRUD
        // ----------------------------------------------------

        public async Task<T?> GetByIdAsync(int id)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Set<T>().FindAsync(id);
            }
        }

        public async Task<List<T>> GetAllAsync()
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                return await context.Set<T>().ToListAsync();
            }
        }

        public async Task AddAsync(T entity)
        {
            
                using (var context = _contextFactory.CreateDbContext())
                {
                    await context.Set<T>().AddAsync(entity);
                    await context.SaveChangesAsync();
                }
            
          
            
        }

        public async Task UpdateAsync(T entity)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                // Attach Entity và đánh dấu là Modified
                context.Attach(entity).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(T entity)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                context.Set<T>().Remove(entity);
                await context.SaveChangesAsync();
            }
        }

        // Phương thức kết hợp: Thêm hoặc Cập nhật
        public async Task SaveAsync(T entity)
        {
            // Giả sử Entity của bạn có thuộc tính Id
            // Cần dùng Reflection hoặc Interface IBaseEntity để kiểm tra Id
            // Do không có thông tin chi tiết về cách lấy Id, ta dùng cách đơn giản nhất:

            // Nếu Id > 0 => Update, ngược lại => Add
            // (Lưu ý: Bạn có thể cần một Interface IEntity có Id để làm việc này)

            using (var context = _contextFactory.CreateDbContext())
            {
                var entry = context.Entry(entity);
                if (entry.State == EntityState.Detached)
                {
                    // Kiểm tra xem Id có được thiết lập không.
                    // Nếu Id == 0, Entity mới => Add.
                    // Nếu Id > 0, Entity đã tồn tại => Update.

                    // Vì T là generic và chúng ta không biết trường Id, nên logic này phức tạp hơn.
                    // Tốt nhất là Service nên gọi AddAsync() hoặc UpdateAsync() rõ ràng.

                    // Tuy nhiên, để đơn giản, ta chỉ cần gọi Update/Add dựa vào trạng thái:
                    if (entry.Entity is BaseSgcEntity baseEntity && baseEntity.Id == 0)
                    {
                        await context.Set<T>().AddAsync(entity);
                    }
                    else
                    {
                        context.Set<T>().Update(entity);
                    }
                }
                // Nếu Entity đã được Attach (có thể xảy ra), chỉ cần SaveChanges

                await context.SaveChangesAsync();
            }
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            using (var context = _contextFactory.CreateDbContext())
            {
                await context.Set<T>().AddRangeAsync(entities);
            }
        }
    }
}
