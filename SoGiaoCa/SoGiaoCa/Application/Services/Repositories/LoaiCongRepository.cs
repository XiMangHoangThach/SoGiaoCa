// File: SoGiaoCa.Infrastructure.Repositories.LoaiCongRepository.cs

using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.Services.Repositories;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Infrastructure.Data;
using System;

public class LoaiCongRepository : GenericRepository<LoaiCong>, ILoaiCongRepository
{
    // Sử dụng IDbContextFactory để đảm bảo an toàn Threading trong Blazor Server
    private readonly IDbContextFactory<SGCDbContext> _contextFactory;

    // Hàm tạo (Constructor)
    public LoaiCongRepository(IDbContextFactory<SGCDbContext> contextFactory)
        : base(contextFactory) // Gọi hàm tạo của GenericRepository
    {
        _contextFactory = contextFactory;
    }

    // Triển khai phương thức đặc thù từ ILoaiCongRepository
    public async Task<List<LoaiCong>> GetAllActiveAsync()
    {
        using (var context = _contextFactory.CreateDbContext())
        {
            // Truy vấn lấy tất cả các bản ghi có Status = 1 (Active/Chưa xóa)
            return await context.Set<LoaiCong>()
                .Where(e => e.Status == 1)
                .ToListAsync();
        }
    }
}